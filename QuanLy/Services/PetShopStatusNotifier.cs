namespace QuanLy.Services
{
    public static class PetShopStatusNotifier
    {
        public static event Action<int>? StatusChanged;

        public static void NotifyStatusChanged(int petId) => StatusChanged?.Invoke(petId);
    }
}
