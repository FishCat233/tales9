namespace Tales9.Items
{
    public static class PlayerInventory
    {
        public static int Wood { get; private set; }

        public static void AddMaterial(MaterialType type, int amount)
        {
            switch (type)
            {
                case MaterialType.Wood:
                    Wood += amount;
                    break;
            }
        }
    }
}
