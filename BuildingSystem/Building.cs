namespace BuildingSystem
{
    public class Building
    {
        private string Name { get; set; }
        private double Height { get; set; }
        private int Floors { get; set; }
        private int Apartments { get; set; }
        private int Entrances { get; set; }

        internal Building(string name)
        {
            Name = name;
        }
        internal Building(string name, double height, int floors, int apartments, int entrances)
        {
            Name = name;
            Height = height;
            Floors = floors;
            Apartments = apartments;
            Entrances = entrances;
        }

        /// <summary>
        /// Вычисляет высоту одного здания.
        /// </summary>
        public double GetFloorHeight()
        {
            if (Floors == 0)
                return 0;
            return Height / Floors;
        }

        /// <summary>
        /// Вычисляет количество квартир в одном подъезде.
        /// </summary>
        public int GetEntrance()
        {
            if (Entrances == 0)
                return 0;
            return (int)Apartments / Entrances;
        }

        /// <summary>
        /// Вычисляет количество квартир на одном этаже.
        /// </summary>
        public int GetFloor()
        {
            if (Floors == 0)
                return 0;
            return (int)Apartments / Floors;
        }

        public override string ToString()
        {
            return $"Здание: {Name}\nВысота: {Height} м\nЭтажей: {Floors}\nКвартир: {Apartments}\nПодъездов: {Entrances}";
        }
    }
}
