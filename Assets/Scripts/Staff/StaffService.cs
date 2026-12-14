namespace CoffeeShopSim {
    public static class StaffService {
        public static int CountRole(StaffRole role) {
            if(CoffeeShopGame.I==null)return 0;
            return CoffeeShopGame.I.Data.staff.FindAll(s=>s.role==role&&s.state==StaffState.Working).Count;
        }
        public static float ProductionMultiplier {
            get { int n=CountRole(StaffRole.Barista);return 1f/(1f+n*.12f); }
        }
    }
}
