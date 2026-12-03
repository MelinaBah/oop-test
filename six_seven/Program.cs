public class Item {
    public string name;
    public double price;

    public Item(string itemName, double itemPrice) {
        name = itemName;
        price = itemPrice;
    }
    public string GetName() {
        return name;
    }
    public double GetPrice() {
        return price;
    }
}

public class NonFoodItem : Item {
    string[] materials;

    public NonFoodItem(string name, double price, string[] nonFoodMaterials) : base(name, price) {
        materials = nonFoodMaterials;
    }
    public string[] GetMaterials() {
        return materials;
    }

    public override string ToString() {
        string list =  "Name: " + name + " Price: " + price + " Materials: ";
        foreach (string value in materials) {
            list+= value;
        }
        return list;
    }
}


public class FoodItem : Item {
    DateTime expiresAt;

    public FoodItem (string name, double price, DateTime foodExpiresAt) : base(name, price) {
        expiresAt = foodExpiresAt;
    }

    public DateTime GetExpiresAt() {
        return expiresAt;
    }

    public override string ToString() {
        return "Name: " + name + " Price: " + price + " Expires at: " + expiresAt;
    }
}

public class Inventory {
    List<Item> items;

    public Inventory() {
        items = new List<Item>();
    }

    public double GetInventoryValue() {
        double total = 0;
        for (int i = 0 ; i<= items.Count()-1 ; i++) {
            total += items[i].GetPrice();
        }
        
        return total;
    }
    public void AddItem (Item newItem) {
        items.Add(newItem);
    }
    public void RemoveItem(Item getGoneItem) {
        items.Remove(getGoneItem);
    }

    public void PrintInventory() {
        foreach (Item item in items) {
            Console.WriteLine(item.ToString());
        }
    }
}

public class Program {
    public static void Main(string[] args) {
        var foodItemList = new FoodItem[10];
        var nonFoodItemList = new NonFoodItem[10];
        long i = 0;
        long u = 0;

        Inventory inv = new Inventory();
        
        for (i = 0 ; i< foodItemList.Length ; i++) {
            foodItemList[i] = new FoodItem("Food #" + (i+1), i+1, new DateTime(i*5000000000000 + 5000000000000)); 
        }

        foreach (FoodItem food in foodItemList) {
            inv.AddItem(food);
        }

        for (u = 0 ; u< nonFoodItemList.Length ; u++) {
            nonFoodItemList[u] = new NonFoodItem("NonFood #" + (u+1), u+1, ["thing " + (u + 1)]);
        }
        foreach (NonFoodItem nonfood in nonFoodItemList) {
            inv.AddItem(nonfood);
        }

        inv.PrintInventory();
        Console.WriteLine(inv.GetInventoryValue());
    }
}