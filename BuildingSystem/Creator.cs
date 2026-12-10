namespace BuildingSystem
{
    public class Creator
    {
        private static Dictionary<int, Building> _buildings = new Dictionary<int, Building>();
        private static int _buildingCount = 0;

        private Creator()
        {
        }

        public static int CreateBuild(string name, double height, int floors, int apartments, int entrances)
        {
            int id = _buildingCount++;
            Building building = new Building(name, height, floors, apartments, entrances);
            _buildings.Add(id, building);
            return id;
        }

        public static int CreateBuild(string name)
        {
            Building building = new Building(name);
            int id = _buildingCount++;
            _buildings.Add(id, building);
            return id;
        }

        public static Building GetBuilding(int id)
        {
            if (_buildings.TryGetValue(id, out Building? building))
            {
                return building;
            }
            else
            {
                throw new ArgumentException("Здание с таким идентификатором не найдено.");
            }
        }

        public static void RemoveBuilding(int id)
        {
            if (_buildings.ContainsKey(id))
            {
                _buildings.Remove(id);
                Console.WriteLine($"Здание с номером {id} успешно удалено.");
            }
            else
            {
                throw new ArgumentException("Здание с таким идентификатором не найдено.");
            }
        }

    }
}
