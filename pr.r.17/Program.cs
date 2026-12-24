using System;
namespace pr.r._17
{
    class Planet
    {
        private string title;
        private string type;
        private string status;
        private bool permissionToLand;
        private double mass;
        private double g;
        private double radius;
        private double p;
        private double levelRadiation;
        private double toxic;
        private double atmosphere;
        private double temperature;

        public string Title
        {
            get { return title; }
            set { title = value; }
        }
        public string Type
        {
            get { return type; }
            set { type = value; }
        }
        public string Status
        {
            get { return status; }
            set { status = value; }
        }
        public bool PermissionToLand
        {
            get { return permissionToLand; }
            set { permissionToLand = value; }
        }
        public double Mass
        {
            get { return mass; }
            set { mass = value; }
        }
        public double G
        {
            get { return g; }
            set { g = value; }
        }
        public double Radius
        {
            get { return radius; }
            set { radius = value; }
        }
        public double P
        {
            get { return p; }
            set { p = value; }
        }
        public double LevelRadiation
        {
            get { return levelRadiation; }
            set { levelRadiation = value; }
        }
        public double Toxic
        {
            get { return toxic; }
            set { toxic = value; }
        }
        public double Atmosphere
        {
            get { return atmosphere; }
            set { atmosphere = value; }
        }
        public double Temperature
        {
            get { return temperature; }
            set { temperature = value; }
        }

        public Planet(string title, string type, string status, bool permissionToLand,
            double mass, double g, double radius, double p, double levelRadiation,
            double toxic, double atmosphere, double temperature)
        {
            InputInfo(title, type, status, permissionToLand, mass, g, radius, p,
                levelRadiation, toxic, atmosphere, temperature);
        }

        public void InputInfo(string title, string type, string status, bool permissionToLand,
            double mass, double g, double radius, double p, double levelRadiation,
            double toxic, double atmosphere, double temperature)
        {
            Title = title;
            Type = type;
            Status = status;
            PermissionToLand = permissionToLand;
            Mass = mass;
            G = g;
            Radius = radius;
            P = p;
            LevelRadiation = levelRadiation;
            Toxic = toxic;
            Atmosphere = atmosphere;
            Temperature = temperature;
        }

        public double CalculateFahrenheit()
        {
            return Temperature * 9 / 5 + 32;
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine("----- Информация о планете: " + Title + " -----");
            Console.WriteLine("Тип: " + Type);
            Console.WriteLine("Статус: " + Status);
            if (PermissionToLand)
            {
                Console.WriteLine("Разрешение на посадку: можно");
            }
            else
            {
                Console.WriteLine("Разрешение на посадку: нельзя");
            }
            Console.WriteLine("Масса: " + Mass + " кг");
            Console.WriteLine("Ускорение свободного падения: " + G + " м/с²");
            Console.WriteLine("Радиус: " + Radius + " м");
            Console.WriteLine("Средняя температура: " + Temperature + " °C");
            Console.WriteLine("Температура по Фаренгейту: " + CalculateFahrenheit() + " °F");
            Console.WriteLine("Давление: " + P + " кПа");
            Console.WriteLine("Уровень радиации: " + LevelRadiation + " мкЗв/ч");
            Console.WriteLine("Концентрация токсичных веществ: " + Toxic + " мг/м³");
            Console.WriteLine("Содержание кислорода в атмосфере: " + Atmosphere + " %");
        }
        ~Planet()
        {
            Console.WriteLine("Объект планеты удаляется.");
        }
    }
    class QuarantinePlanet : Planet
    {
        private DateTime inputDate;
        private double riskOfInfection;
        public DateTime InputDate
        {
            get { return inputDate; }
            set { inputDate = value; }
        }
        public double RiskOfInfection
        {
            get { return riskOfInfection; }
            set { riskOfInfection = value; }
        }
        public QuarantinePlanet(string title, string type, string status, bool permissionToLand,
            double mass, double g, double radius, double p, double levelRadiation,
            double toxic, double atmosphere, double temperature,
            DateTime inputDate, double riskOfInfection)
            : base(title, type, status, permissionToLand, mass, g, radius, p,
                levelRadiation, toxic, atmosphere, temperature)
        {
            InputQuarantineInfo(inputDate, riskOfInfection);
        }
        public void InputQuarantineInfo(DateTime inputDate, double riskOfInfection)
        {
            InputDate = inputDate;
            RiskOfInfection = riskOfInfection;
        }
        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine("Дата карантина: " + InputDate.ToShortDateString());
            Console.WriteLine("Риск заражения: " + RiskOfInfection + " %");
        }
        ~QuarantinePlanet()
        {
            Console.WriteLine("Объект удаляется.");
        }
    }
    class Program
    {
        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Ошибка: " + ex.Message);
            Console.ForegroundColor = ConsoleColor.White;
        }
        static void Main(string[] args)
        {
            Console.Title = "Практическая работа № 13";
            Console.BackgroundColor = ConsoleColor.DarkMagenta;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();
            Console.WriteLine("Здравствуйте!");
            bool repeat = true;
            while (repeat)
            {
                try
                {
                    string title;
                    do
                    {
                        Console.WriteLine("Введите название планеты:");
                        title = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(title))
                            HandleError(new Exception("Название не должно быть пустым."));
                    }
                    while (string.IsNullOrWhiteSpace(title));

                    string type = "";
                    while (type == "")
                    {
                        Console.WriteLine("Выберите тип планеты:");
                        Console.WriteLine("1 - Землеподобная");
                        Console.WriteLine("2 - Газовая");
                        Console.WriteLine("3 - Ледяная");
                        string typeChoice = Console.ReadLine();

                        switch (typeChoice)
                        {
                            case "1":
                                type = "Землеподобная";
                                break;
                            case "2":
                                type = "Газовая";
                                break;
                            case "3":
                                type = "Ледяная";
                                break;
                            default:
                                HandleError(new Exception("Нет такого варианта. Попробуйте еще раз."));
                                break;
                        }
                    }
                    string quarantineChoice = "";
                    while (quarantineChoice != "1" && quarantineChoice != "2")
                    {
                        Console.WriteLine("Планета находится в карантине?");
                        Console.WriteLine("1 - Да");
                        Console.WriteLine("2 - Нет");
                        quarantineChoice = Console.ReadLine();
                        switch (quarantineChoice)
                        {
                            case "1":
                            case "2":
                                break;
                            default:
                                HandleError(new Exception("Введите 1 или 2."));
                                break;
                        }
                    }
                    string status;
                    DateTime inputDate = DateTime.Now;
                    double riskOfInfection = 0;

                    if (quarantineChoice == "1")
                    {
                        status = "На карантине";
                        Console.WriteLine("Введите дату карантина:");
                        inputDate = Convert.ToDateTime(Console.ReadLine());

                        do
                        {
                            Console.WriteLine("Введите риск заражения (0–100 %):");
                            riskOfInfection = Convert.ToDouble(Console.ReadLine());

                            if (riskOfInfection < 0 || riskOfInfection > 100)
                                HandleError(new Exception("Риск должен быть от 0 до 100."));
                        }
                        while (riskOfInfection < 0 || riskOfInfection > 100);
                    }
                    else
                    {
                        string statusChoice = "";
                        while (statusChoice != "1" && statusChoice != "2")
                        {
                            Console.WriteLine("Выберите статус планеты:");
                            Console.WriteLine("1 - Открыта");
                            Console.WriteLine("2 - Закрыта");
                            statusChoice = Console.ReadLine();

                            switch (statusChoice)
                            {
                                case "1":
                                    status = "Открыта";
                                    break;
                                case "2":
                                    status = "Закрыта";
                                    break;
                                default:
                                    HandleError(new Exception("Введите 1 или 2."));
                                    break;
                            }
                        }
                        if (statusChoice == "1")
                            status = "Открыта";
                        else
                            status = "Закрыта";
                    }
                    string landChoice = "";
                    while (landChoice != "1" && landChoice != "2")
                    {
                        Console.WriteLine("Разрешение на посадку:");
                        Console.WriteLine("1 - Запрещено");
                        Console.WriteLine("2 - Разрешено");
                        landChoice = Console.ReadLine();
                        switch (landChoice)
                        {
                            case "1":
                            case "2":
                                break;
                            default:
                                HandleError(new Exception("Введите 1 или 2."));
                                break;
                        }
                    }
                    bool permissionToLand = landChoice == "2";
                    Console.WriteLine("Введите массу планеты (кг):");
                    double mass = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Введите ускорение свободного падения (м/с²):");
                    double g = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Введите радиус планеты (м):");
                    double radius = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Введите среднюю температуру (°C):");
                    double temperature = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Введите давление (кПа):");
                    double p = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Введите уровень радиации (мкЗв/ч):");
                    double levelRadiation = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Введите концентрацию токсичных веществ (мг/м³):");
                    double toxic = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Введите содержание кислорода в атмосфере (0–100 %):");
                    double atmosphere = Convert.ToDouble(Console.ReadLine());
                    while (atmosphere < 0 || atmosphere > 100)
                    {
                        HandleError(new Exception("Содержание кислорода должно быть от 0 до 100 %."));
                        Console.WriteLine("Введите содержание кислорода в атмосфере (0–100 %):");
                        atmosphere = Convert.ToDouble(Console.ReadLine());
                    }
                    Planet planet;
                    if (quarantineChoice == "1")
                    {
                        planet = new QuarantinePlanet(title, type, status, permissionToLand,
                            mass, g, radius, p, levelRadiation, toxic, atmosphere,
                            temperature, inputDate, riskOfInfection);
                    }
                    else
                    {
                        planet = new Planet(title, type, status, permissionToLand,
                            mass, g, radius, p, levelRadiation, toxic, atmosphere,
                            temperature);
                    }
                    planet.PrintInfo();
                    string answer = "";
                    bool validAnswer = false;
                    while (!validAnswer)
                    {
                        Console.WriteLine("Хотите выполнить программу еще раз? (1 - Да, 0 - Нет):");
                        answer = Console.ReadLine();
                        switch (answer)
                        {
                            case "1":
                                repeat = true;
                                validAnswer = true;
                                break;
                            case "0":
                                repeat = false;
                                validAnswer = true;
                                break;
                            default:
                                HandleError(new Exception("Нет такого варианта. Попробуйте еще раз."));
                                break;
                        }
                    }
                }
                catch (FormatException fex)
                {
                    HandleError(fex);

                }
                catch (OverflowException oex)
                {
                    HandleError(oex);

                }
                catch (ArgumentException aex)
                {
                    HandleError(aex);

                }
                catch (Exception ex)
                {
                    HandleError(ex);

                }
            }
        }
    }
}