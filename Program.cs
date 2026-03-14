namespace SmartHomeDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("ДЕМОНСТРАЦИЯ ПАТТЕРНОВ ПРОЕКТИРОВАНИЯ");
            Console.WriteLine("Система управления умным домом");
            Console.WriteLine("==========================================\n");

            // ========== 1. ДЕМОНСТРАЦИЯ SINGLETON И ABSTRACT FACTORY ==========
            Console.WriteLine("--- ЧАСТЬ 1: Singleton и Abstract Factory ---\n");
            
            // Демонстрация Singleton - получаем единственный экземпляр контроллера
            SmartHomeController controller = SmartHomeController.Instance;
            Console.WriteLine($"1. Получен экземпляр SmartHomeController: {controller.GetHashCode()}");
            
            // Пытаемся получить еще один экземпляр (должен быть тот же)
            SmartHomeController anotherControllerRef = SmartHomeController.Instance;
            Console.WriteLine($"2. Повторное получение экземпляра: {anotherControllerRef.GetHashCode()}");
            Console.WriteLine($"   Это тот же объект? {controller == anotherControllerRef}\n");

            // Демонстрация Abstract Factory - создаем устройства от разных брендов
            Console.WriteLine("3. Создание устройств через Abstract Factory (Brand A):");
            IDeviceFactory brandAFactory = new BrandADeviceFactory();
            Light brandALight = brandAFactory.CreateLight("Living Room");
            Thermostat brandAThermostat = brandAFactory.CreateThermostat("Living Room");
            MotionSensor brandASensor = brandAFactory.CreateSensor("Entrance");
            
            Console.WriteLine($"   - {brandALight.Description} в комнате {brandALight.Room}");
            Console.WriteLine($"   - {brandAThermostat.Description} в комнате {brandAThermostat.Room}");
            Console.WriteLine($"   - {brandASensor.Description} в комнате {(brandASensor.GetType().GetField("room_", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(brandASensor) ?? "Unknown")}\n");

            Console.WriteLine("4. Создание устройств через Abstract Factory (Brand B):");
            IDeviceFactory brandBFactory = new BrandBDeviceFactory();
            Light brandBLight = brandBFactory.CreateLight("Bedroom");
            Thermostat brandBThermostat = brandBFactory.CreateThermostat("Bedroom");
            MotionSensor brandBSensor = brandBFactory.CreateSensor("Backyard");
            
            Console.WriteLine($"   - {brandBLight.Description} в комнате {brandBLight.Room}");
            Console.WriteLine($"   - {brandBThermostat.Description} в комнате {brandBThermostat.Room}");
            Console.WriteLine($"   - {brandBSensor.Description} в комнате {(brandBSensor.GetType().GetField("room_", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(brandBSensor) ?? "Unknown")}\n");

            // Регистрируем устройства в контроллере
            controller.RegisterDevice(brandALight, "LivingRoomLight");
            controller.RegisterDevice(brandAThermostat, "LivingRoomThermostat");
            controller.RegisterDevice(brandASensor, "EntranceSensor");
            
            Console.WriteLine("5. Устройства зарегистрированы в SmartHomeController\n");

            // ========== 2. ДЕМОНСТРАЦИЯ BUILDER И PROTOTYPE ==========
            Console.WriteLine("--- ЧАСТЬ 2: Builder и Prototype ---\n");

            // Создаем сложный сценарий с помощью Builder
            AutomationRoutine eveningRoutine = new AutomationRoutineBuilder()
                .AddTurnOnCommand("Living Room Light")
                .AddSetTemperatureCommand("Thermostat", 22)
                .AddLockCommand("Front Door")
                .AddWaitCommand(5)
                .AddUnlockCommand("Garage Door")
                .Build();

            Console.WriteLine("6. Создан сценарий через Builder:");
            eveningRoutine.Execute();
            Console.WriteLine();

            // Демонстрация Prototype - клонирование сценария
            AutomationRoutine clonedRoutine = eveningRoutine.Clone();
            Console.WriteLine("7. Сценарий клонирован через Prototype (поверхностное копирование):");
            
            // Изменяем оригинал (добавляем описание через рефлексию для демонстрации независимости)
            var descriptionField = typeof(AutomationRoutine).GetField("Description", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (descriptionField != null)
            {
                string originalDesc = (string)descriptionField.GetValue(eveningRoutine);
                descriptionField.SetValue(eveningRoutine, originalDesc + " [MODIFIED]");
            }
            
            Console.WriteLine("   Оригинал после модификации:");
            eveningRoutine.Execute();
            Console.WriteLine("   Клон (независимый):");
            clonedRoutine.Execute();
            Console.WriteLine();

            // ========== 3. ДЕМОНСТРАЦИЯ COMMAND PATTERN ==========
            Console.WriteLine("--- ЧАСТЬ 3: Command Pattern ---\n");

            // Создаем отдельное устройство для демонстрации команд
            Light demoLight = new Light("Demo Room", "Demo Light");
            
            // Создаем команды
            ICommand turnOn = new TurnOnCommand(demoLight);
            ICommand turnOff = new TurnOffCommand(demoLight);

            Console.WriteLine("8. Прямое выполнение команд:");
            Console.WriteLine($"   Начальное состояние: {demoLight.GetStatus()}");
            turnOn.Execute();
            Console.WriteLine($"   После Execute (TurnOn): {demoLight.GetStatus()}");
            turnOff.Execute();
            Console.WriteLine($"   После Execute (TurnOff): {demoLight.GetStatus()}");
            turnOn.Unexecute(); // Демонстрация Undo (Unexecute для TurnOn вернет в Off)
            Console.WriteLine($"   После Unexecute (TurnOn -> Undo): {demoLight.GetStatus()}\n");

            // Использование CommandScheduler
            CommandScheduler scheduler = new CommandScheduler();
            scheduler.ScheduleCommand(turnOn);
            scheduler.ScheduleCommand(turnOff);
            scheduler.ScheduleCommand(turnOn);
            
            Console.WriteLine("9. Планировщик команд (CommandScheduler):");
            Console.WriteLine("   Запланированы команды: On -> Off -> On");
            scheduler.ExecuteCommands();
            Console.WriteLine($"   Финальное состояние после выполнения всех команд: {demoLight.GetStatus()}\n");

            // ========== 4. ДЕМОНСТРАЦИЯ MACRO COMMAND (COMPOSITE) ==========
            Console.WriteLine("--- ЧАСТЬ 4: Macro Command (Composite) ---\n");

            // Создаем макрокоманду для включения всего в гостиной
            MacroCommand livingRoomMacro = new MacroCommand();
            livingRoomMacro.AddCommand(new TurnOnCommand(brandALight));
            livingRoomMacro.AddCommand(new SetTemperatureCommand(brandAThermostat, 23));
            livingRoomMacro.AddCommand(new SetMotionCommand(brandASensor));

            Console.WriteLine("10. Создана макрокоманда (включить свет, установить 23°, активировать датчик):");
            Console.WriteLine($"    Состояние до выполнения макроса:");
            Console.WriteLine($"    - Свет: {brandALight.GetStatus()}");
            Console.WriteLine($"    - Термостат: {brandAThermostat.GetStatus()}");
            Console.WriteLine($"    - Датчик: {brandASensor.GetStatus()}");
            
            livingRoomMacro.Execute();
            
            Console.WriteLine($"\n    Состояние после выполнения макроса:");
            Console.WriteLine($"    - Свет: {brandALight.GetStatus()}");
            Console.WriteLine($"    - Термостат: {brandAThermostat.GetStatus()}");
            Console.WriteLine($"    - Датчик: {brandASensor.GetStatus()}");
            
            livingRoomMacro.Unexecute();
            
            Console.WriteLine($"\n    Состояние после Unexecute (отмена макроса):");
            Console.WriteLine($"    - Свет: {brandALight.GetStatus()}");
            Console.WriteLine($"    - Термостат: {brandAThermostat.GetStatus()}");
            Console.WriteLine($"    - Датчик: {brandASensor.GetStatus()}\n");

            // ========== 5. ДЕМОНСТРАЦИЯ MEMENTO PATTERN ==========
            Console.WriteLine("--- ЧАСТЬ 5: Memento Pattern ---\n");

            Thermostat mementoThermostat = new Thermostat("Office", "Test Thermostat");
            Console.WriteLine($"11. Начальное состояние термостата: {mementoThermostat.GetStatus()}");
            
            // Сохраняем состояние через команду (которая внутри использует Memento)
            SetTemperatureCommand tempCommand = new SetTemperatureCommand(mementoThermostat, 25);
            tempCommand.Execute();
            Console.WriteLine($"    После установки 25°: {mementoThermostat.GetStatus()}");
            
            // Отменяем через Unexecute (восстанавливаем из Memento)
            tempCommand.Unexecute();
            Console.WriteLine($"    После отмены (Unexecute): {mementoThermostat.GetStatus()}\n");

            // Прямая работа с Memento
            var memento = mementoThermostat.CreateMemento();
            tempCommand.Execute(); // Устанавливаем 25°
            Console.WriteLine($"    Прямая работа с Memento: установили 25° -> {mementoThermostat.GetStatus()}");
            mementoThermostat.Restore(memento);
            Console.WriteLine($"    Восстановили из Memento: {mementoThermostat.GetStatus()}\n");

            // ========== 6. ДЕМОНСТРАЦИЯ STATE PATTERN ==========
            Console.WriteLine("--- ЧАСТЬ 6: State Pattern ---\n");

            Light stateLight = new Light("State Room", "State Demo Light");
            Console.WriteLine("12. Демонстрация State Pattern для Light:");
            Console.WriteLine($"    Начальное состояние: {stateLight.GetStatus()}");
            
            stateLight.SetState(new onState());
            Console.WriteLine($"    После установки onState: {stateLight.GetStatus()}");
            
            stateLight.SetState(new DimmedState(50));
            Console.WriteLine($"    После установки DimmedState (50%): {stateLight.GetStatus()}");
            
            stateLight.SetState(new offState());
            Console.WriteLine($"    После установки offState: {stateLight.GetStatus()}\n");

            // Демонстрация Door с улучшенными состояниями
            Door stateDoor = new Door("Main Entrance", "Smart Door");
            Console.WriteLine("13. Демонстрация State Pattern для Door (улучшенные состояния):");
            Console.WriteLine($"    Начальное состояние: {stateDoor.GetStatus()}");
            
            stateDoor.SetState(new UnlockedClosedState());
            Console.WriteLine($"    После UnlockedClosedState: {stateDoor.GetStatus()}");
            
            stateDoor.SetState(new UnlockedOpenedState());
            Console.WriteLine($"    После UnlockedOpenedState: {stateDoor.GetStatus()}");
            
            stateDoor.SetState(new LockState());
            Console.WriteLine($"    После LockState: {stateDoor.GetStatus()}\n");

            // ========== 7. КОМПЛЕКСНАЯ ДЕМОНСТРАЦИЯ ==========
            Console.WriteLine("--- ЧАСТЬ 7: Комплексная демонстрация всех паттернов вместе ---\n");

            // Создаем новый контроллер для чистой демонстрации
            SmartHomeController complexController = SmartHomeController.Instance;
            
            // Создаем устройства через фабрику
            IDeviceFactory factory = new BrandADeviceFactory();
            Light livingLight = factory.CreateLight("Living Room");
            Thermostat livingThermostat = factory.CreateThermostat("Living Room");
            Door frontDoor = new Door("Front Door", "Smart Lock");
            MotionSensor motionSensor = factory.CreateSensor("Living Room");
            
            // Регистрируем
            complexController.RegisterDevice(livingLight, "LivingLight");
            complexController.RegisterDevice(livingThermostat, "LivingThermostat");
            complexController.RegisterDevice(frontDoor, "FrontDoor");
            complexController.RegisterDevice(motionSensor, "MotionSensor");
            
            Console.WriteLine("14. Сценарий 'Прибытие домой':");
            
            // Создаем макрокоманду для сценария "Прибытие домой"
            MacroCommand arrivalMacro = new MacroCommand();
            arrivalMacro.AddCommand(new OpenDoorCommand(frontDoor));
            arrivalMacro.AddCommand(new TurnOnCommand(livingLight));
            arrivalMacro.AddCommand(new SetTemperatureCommand(livingThermostat, 21));
            
            Console.WriteLine("    Текущее состояние:");
            Console.WriteLine($"    - Дверь: {frontDoor.GetStatus()}");
            Console.WriteLine($"    - Свет: {livingLight.GetStatus()}");
            Console.WriteLine($"    - Термостат: {livingThermostat.GetStatus()}");
            Console.WriteLine($"    - Датчик движения: {motionSensor.GetStatus()}");
            
            // Выполняем макрокоманду
            Console.WriteLine("\n    >>> Выполнение макрокоманды 'Прибытие домой'...");
            arrivalMacro.Execute();
            
            // Датчик движения срабатывает отдельно
            SetMotionCommand triggerMotion = new SetMotionCommand(motionSensor);
            triggerMotion.Execute();
            
            Console.WriteLine("\n    Состояние после выполнения:");
            Console.WriteLine($"    - Дверь: {frontDoor.GetStatus()}");
            Console.WriteLine($"    - Свет: {livingLight.GetStatus()}");
            Console.WriteLine($"    - Термостат: {livingThermostat.GetStatus()}");
            Console.WriteLine($"    - Датчик движения: {motionSensor.GetStatus()}");
            
            // Сохраняем состояние через Memento
            var savedLightState = livingLight.CreateMemento();
            var savedDoorState = frontDoor.CreateMemento();
            
            Console.WriteLine("\n    >>> Состояние сохранено в Memento");
            
            // Меняем состояние
            Console.WriteLine("\n    >>> Прошло 2 часа, уходим спать...");
            arrivalMacro.Unexecute(); // Отмена макроса (закрываем дверь, выключаем свет, сбрасываем температуру)
            triggerMotion.Unexecute(); // Отмена датчика
            
            Console.WriteLine("\n    Состояние после отмены:");
            Console.WriteLine($"    - Дверь: {frontDoor.GetStatus()}");
            Console.WriteLine($"    - Свет: {livingLight.GetStatus()}");
            Console.WriteLine($"    - Термостат: {livingThermostat.GetStatus()}");
            Console.WriteLine($"    - Датчик движения: {motionSensor.GetStatus()}");
            
            // Восстанавливаем из Memento
            Console.WriteLine("\n    >>> Восстановление из Memento (передумали спать, возвращаемся в гостиную)...");
            livingLight.Restore(savedLightState);
            frontDoor.Restore(savedDoorState);
            // Термостат и датчик не сохраняли отдельно, но для демонстрации показываем
            
            Console.WriteLine("\n    Состояние после восстановления:");
            Console.WriteLine($"    - Дверь: {frontDoor.GetStatus()}");
            Console.WriteLine($"    - Свет: {livingLight.GetStatus()}");
            Console.WriteLine($"    - Термостат: {livingThermostat.GetStatus()}");
            Console.WriteLine($"    - Датчик движения: {motionSensor.GetStatus()}");
            
            Console.WriteLine("\n==========================================");
            Console.WriteLine("ДЕМОНСТРАЦИЯ ЗАВЕРШЕНА");
            Console.WriteLine("==========================================");
            
            Console.ReadLine();
        }
    }
}