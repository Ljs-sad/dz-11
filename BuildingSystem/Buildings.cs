namespace BuildingSystem
{
    public class Buildings
    {
        private Building[] _buildings = new Building[10];

        public Building this[int index]
        {
            get
            {
                if (index < 0 || index >= _buildings.Length)
                {
                    throw new IndexOutOfRangeException("Недопустимый аргумент!");
                }
                return _buildings[index];
            }
            set
            {
                if (index < 0 || index >= _buildings.Length)
                {
                    throw new IndexOutOfRangeException("Недопустимый аргумент!");
                }
                _buildings[index] = value;
            }
        }
    }
}
