using BankSystem;

namespace BuildingsSystem
{
    [BuildingSaving("ALICE", "KFU")]
    public class Building
    {
        private static uint _buildingNextNumber = 1;
        private string _buildingNumber;
        private double _height;
        private int _floors;
        private int _apartments;
        private int _entrances;

        public string BuildingNumber
        {
            get { return _buildingNumber; }
        }

        private void GenerateBuildingNumber()
        {
            _buildingNumber = $"BLD-{_buildingNextNumber}";
            _buildingNextNumber++;
        }
        
        public double Height
        {
            get { return _height; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Высота здания не может быть отрицательной.");
                }
                _height = value;
            }
        }

        public int Floors
        {
            get { return _floors; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Количество этажей не может быть отрицательным.");
                }
                _floors = value;
            }
        }

        public int Apartments
        {
            get { return _apartments; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Количество квартир не может быть отрицательным.");
                }
                _apartments = value;
            }
        }

        public int Entrances
        {
            get { return _entrances; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Количество подъездов не может быть отрицательным.");
                }
                _entrances = value;
            }
        }

        internal Building(double height, int floors, int apartments, int entrances)
        {
            Height = height;
            Floors = floors;
            Apartments = apartments;
            Entrances = entrances;
            GenerateBuildingNumber();        }

        /// <summary>
        /// Вычисляет высоту одного здания.
        /// </summary>
        public double GetFloorHeight()
        {
            if (_floors == 0)
                return 0;
            return _height / _floors;
        }

        /// <summary>
        /// Вычисляет количество квартир в одном подъезде.
        /// </summary>
        public int GetEntrance()
        {
            if (_entrances == 0)
                return 0;
            return (int)_apartments / _entrances;
        }

        /// <summary>
        /// Вычисляет количество квартир на одном этаже.
        /// </summary>
        public int GetFloor()
        {
            if (_floors == 0)
                return 0;
            return (int)_apartments / _floors;
        }

        public override string ToString()
        {
            return $"Здание: {BuildingNumber}\nВысота: {_height} м\nЭтажей: {_floors}\nКвартир: {_apartments}\nПодъездов: {_entrances}";
        }
    }
}
