namespace BuildingsSystem
{
    public class Creator
    {
        private static Dictionary<string, Building> _buildings = new();

        private Creator()
        {
        }

        public static string CreateBuild(double height, int floors, int apartments, int entrances)
        {
            Building building = new Building(height, floors, apartments, entrances);
            _buildings.Add(building.BuildingNumber, building);
            return building.BuildingNumber;
        }

        public static Building? GetBuilding(string id)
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

        public static void RemoveBuilding(string id)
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
