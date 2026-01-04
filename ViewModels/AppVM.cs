using System;
using System.Collections.ObjectModel;
using LostAndFoundApp.Models;

namespace LostAndFoundApp.ViewModels
{
    public static class AppVM
    {
        public static ObservableCollection<LostItem> Items { get; set; } = new ObservableCollection<LostItem>();

        static AppVM()
        {
           
            var p1 = new Person("John", "Doe", "555-0100");
            var item1 = new LostItem(1, "Black Wallet", ItemStatus.Found)
            {
                FoundLocation = "Cafeteria",
                Finder = p1,
               
                DateRecord = DateTime.Now.AddDays(-5)
            };

            
            var p2 = new Person("Jane", "Smith", "555-0123");
            var item2 = new LostItem(2, "iPhone Charger", ItemStatus.Lost)
            {
                FoundLocation = "Library",
                Finder = p2,
                DateRecord = DateTime.Now.AddDays(-2)
            };

            Items.Add(item1);
            Items.Add(item2);
        }

        public static void AddItem(string name, string loc, string finderName, string finderPhone)
        {
            
            ItemStatus statusToSet;

            if (string.IsNullOrWhiteSpace(finderName))
            {
                statusToSet = ItemStatus.Lost; 
                finderName = "Unknown"; 
                finderPhone = "-";
            }
            else
            {
                statusToSet = ItemStatus.Found; 
            }

            var finderPerson = new Person(finderName, "", finderPhone);

            var newItem = new LostItem(Items.Count + 1, name, statusToSet)
            {
                FoundLocation = loc,
                Finder = finderPerson,
                
                DateRecord = DateTime.Now
            };
            Items.Add(newItem);
        }

        public static void DeleteItem(LostItem item)
        {
            if (Items.Contains(item)) Items.Remove(item);
        }

        public static void UpdateStatus()
        {
           
        }
    }
}