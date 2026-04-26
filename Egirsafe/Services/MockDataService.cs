using Egirsafe.Models;

namespace Egirsafe.Services;

public static class MockDataService
{
    public static User GetMockUser()
    {
        return new User
        {
            Id = "user1",
            Name = "Alper Capan",
            Email = "alper@example.com",
            ProfileImageUrl = "dotnet_bot.png",
            TotalPoints = 347,
            Level = 3,
            BadgeIds = new List<string> { "badge_1" },
            Seeds = 15,
            CrackedSeeds = 3,
            Saplings = 1,
            Trees = 0,
            WheelSpins = 2,
            CarbonFootprintSaved = 1.8,
            WasteCollected = 3.5,
            TotalSteps = 5234,
            TreesPlanted = 1,
            AnimalsHelped = 4,
            CreatedAt = DateTime.Now.AddMonths(-2),
            LastActiveAt = DateTime.Now
        };
    }

    public static List<GeoLocation> GetMockLocations()
    {
        return new List<GeoLocation>
        {
            new()
            {
                Id = "1",
                Name = "Egirdir Golu",
                Description = "Turkiye'nin 4. buyuk golu",
                Latitude = 38.0541,
                Longitude = 30.8576,
                BasePoints = 25,
                CurrentCrowdLevel = 87,
                Category = "Gol",
                Rating = 4.5,
                ImageUrl = "egirdir.jpg",
                IsActive = true
            },
            new()
            {
                Id = "2",
                Name = "Kovada Golu",
                Description = "Sakli cennet",
                Latitude = 37.9745,
                Longitude = 30.9123,
                BasePoints = 25,
                CurrentCrowdLevel = 34,
                Category = "Gol",
                Rating = 4.8,
                ImageUrl = "kovada.jpg",
                IsActive = true
            },
            new()
            {
                Id = "3",
                Name = "Golcuk",
                Description = "Dingin doga",
                Latitude = 37.8956,
                Longitude = 30.5234,
                BasePoints = 30,
                CurrentCrowdLevel = 23,
                Category = "Gol",
                Rating = 4.7,
                ImageUrl = "golcuk.jpg",
                IsActive = true
            },
            new()
            {
                Id = "4",
                Name = "Yazili Kanyon",
                Description = "Muhtesem doga",
                Latitude = 38.1234,
                Longitude = 30.7456,
                BasePoints = 20,
                CurrentCrowdLevel = 45,
                Category = "Kanyon",
                Rating = 4.6,
                ImageUrl = "yazili.jpg",
                IsActive = true
            },
            new()
            {
                Id = "5",
                Name = "Salda Golu",
                Description = "Turkiye'nin Maldivleri",
                Latitude = 37.5235,
                Longitude = 29.6714,
                BasePoints = 25,
                CurrentCrowdLevel = 60,
                Category = "Gol",
                Rating = 4.9,
                ImageUrl = "salda.jpg",
                IsActive = true
            }
        };
    }

    public static List<Badge> GetMockBadges()
    {
        return new List<Badge>
        {
            new() { Id = "badge_1", Name = "Su Dostu", Description = "4 farkli golu ziyaret et", IconUrl = "badge_water.png", Type = BadgeType.VisitLakes, RequiredCount = 4 },
            new() { Id = "badge_2", Name = "Cevre Sampiyonu", Description = "10 kg cop topla", IconUrl = "badge_waste.png", Type = BadgeType.CollectWaste, RequiredCount = 10 },
            new() { Id = "badge_3", Name = "Gul Koruyucusu", Description = "5 yerel ureticiyi destekle", IconUrl = "badge_rose.png", Type = BadgeType.LocalPurchase, RequiredCount = 5 },
            new() { Id = "badge_4", Name = "Yesil Gezgin", Description = "500 puan topla", IconUrl = "badge_green.png", Type = BadgeType.TotalPoints, RequiredCount = 500 },
            new() { Id = "badge_5", Name = "Karbon Sifir", Description = "7 gun ust uste arac kullanma", IconUrl = "badge_carbon.png", Type = BadgeType.CarbonNeutral, RequiredCount = 7 },
            new() { Id = "badge_6", Name = "Egirdir Koruyucusu", Description = "10 kez temizlik etkinligine katil", IconUrl = "badge_special.png", Type = BadgeType.Special, RequiredCount = 10 }
        };
    }

    public static List<Coupon> GetMockCoupons()
    {
        return new List<Coupon>
        {
            new() { Id = "coupon_1", BusinessName = "Gol Mutfagi", BusinessLogo = "restaurant.png", DiscountText = "%15 Indirim", RequiredPoints = 100, Category = CouponCategory.Restaurant, Description = "Tum menude gecerli", IsActive = true },
            new() { Id = "coupon_2", BusinessName = "Lavanta Otel", BusinessLogo = "hotel.png", DiscountText = "%20 Indirim", RequiredPoints = 200, Category = CouponCategory.Accommodation, Description = "Konaklama indirimi", IsActive = true },
            new() { Id = "coupon_3", BusinessName = "Doga Turlari", BusinessLogo = "activity.png", DiscountText = "%10 Indirim", RequiredPoints = 150, Category = CouponCategory.Activity, Description = "Tekne turu indirimi", IsActive = true }
        };
    }

    public static List<DailyQuest> GetMockDailyQuests(string userId)
    {
        return new List<DailyQuest>
        {
            new() {
                Id = "quest_1", UserId = userId, Date = DateTime.Today,
                Type = QuestType.Steps, Category = QuestCategory.Health,
                Title = "5,000 adim yuru",
                Description = "Aktif kal, dunyaya iyilik yap",
                Points = 20, SeedReward = 2,
                CurrentProgress = 5234, TargetValue = 5000, Unit = "adim",
                IsCompleted = true, CompletedAt = DateTime.Now.AddHours(-2)
            },
            new() {
                Id = "quest_2", UserId = userId, Date = DateTime.Today,
                Type = QuestType.CollectWaste, Category = QuestCategory.Environment,
                Title = "1 kg cop topla",
                Description = "Cop toplayip fotografla",
                Points = 50, SeedReward = 2,
                CurrentProgress = 0, TargetValue = 1, Unit = "kg"
            },
            new() {
                Id = "quest_3", UserId = userId, Date = DateTime.Today,
                Type = QuestType.LocalPurchase, Category = QuestCategory.Environment,
                Title = "Yerel uretici",
                Description = "Yerel uretici/pazardan alisveris yap",
                Points = 20, SeedReward = 1,
                CurrentProgress = 0, TargetValue = 1, Unit = "alisveris"
            },
            new() {
                Id = "quest_4", UserId = userId, Date = DateTime.Today,
                Type = QuestType.AnimalFeeding, Category = QuestCategory.Community,
                Title = "Kedi/kopek besle",
                Description = "Sokak hayvanini besle (fotograf)",
                Points = 30, SeedReward = 2,
                CurrentProgress = 0, TargetValue = 1, Unit = ""
            },
            new() {
                Id = "quest_5", UserId = userId, Date = DateTime.Today,
                Type = QuestType.PublicTransport, Category = QuestCategory.Environment,
                Title = "Toplu tasima kullan",
                Description = "Bugun toplu tasima kullan",
                Points = 15, SeedReward = 1,
                CurrentProgress = 0, TargetValue = 1, Unit = ""
            }
        };
    }

    public static List<LeaderboardEntry> GetMockLeaderboard()
    {
        return new List<LeaderboardEntry>
        {
            new() { Rank = 1, UserId = "u1", UserName = "Ayse K.", Points = 842 },
            new() { Rank = 2, UserId = "u2", UserName = "Mehmet Y.", Points = 756 },
            new() { Rank = 3, UserId = "u3", UserName = "Zeynep A.", Points = 689 },
            new() { Rank = 4, UserId = "u4", UserName = "Ali R.", Points = 523 },
            new() { Rank = 5, UserId = "u5", UserName = "Fatma S.", Points = 478 },
            new() { Rank = 18, UserId = "user1", UserName = "Alper C.", Points = 347, IsCurrentUser = true }
        };
    }
}
