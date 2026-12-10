namespace BuildingsSystem
{
    public class Buildings
    {
        private Building?[] _buildings = new Building[10];

        public Building? this[string number]
        {
            get
            {
                foreach (Building? build in _buildings)
                {
                    if (build is not null && build.BuildingNumber == number)
                    {
                        return build;
                    }
                }

                return null;
            }
        }
    }
}
