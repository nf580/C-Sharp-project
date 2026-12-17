// Урок 8, задание 2

SmartLamp smartlamp1 = new SmartLamp();
SmartLamp smartlamp2 = new SmartLamp();
smartlamp1.TurnOn();
smartlamp1.SetBrightness(12);
smartlamp2.SetBrightness(150);
smartlamp2.TurnOff();
smartlamp1.PrintInfo();
smartlamp2.PrintInfo();
