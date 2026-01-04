# Lost and Found Management System (Term Project)

**Student Name:** SUDENAZ KÖSE

---

## 📖 Project Overview & Scope

### 1. Full Scale Intention (Real-World Vision)
In a real-world scenario (Full Scale), this application is designed to be a centralized database for large facilities like universities or airports. The complete vision includes:
* **Database Integration:** Connecting to an SQL Server to store thousands of records permanently.
* **User Roles:** Separate logins for "Admins" (Security Personnel) and "Users" (Students/Staff).
* **Notifications:** Sending automated SMS or Email to the owner when an item matches a "Lost" report.

### 2. Testing Model (Current Submission)
In this submitted **Testing Model**, the project focuses on demonstrating the core **Object-Oriented Programming (OOP)** principles and Logic implementation as required for the final exam.
* **In-Memory Data:** It uses `ObservableCollection` to simulate database operations dynamically.
* **Logic Simulation:** It simulates the "Lost" vs "Found" status logic based on user input validation.
* **Dynamic Calculation:** It performs dynamic date calculations (`DaysLost`) to prove data manipulation capabilities without static values.

---

## 🚀 Key Features & Technical Compliance

Per the final exam requirements, this project implements the following technical specifications:

### 1. Real-World Class Definitions
The project is built upon three distinct classes representing real-life objects:
* **`LostItem.cs`:** Represents the physical item. It encapsulates properties like Name, Location, Date, and Status.
* **`Person.cs`:** Represents the finder. This class is used as a property inside `LostItem` (Composition), demonstrating a "Has-A" relationship.
* **`AppVM.cs`:** A ViewModel class that manages the application state and the collection of items (`ObservableCollection`) for the UI.

### 2. Input Validation (Control Flow)
The application does not accept invalid data.
* **Logic:** Inside the `Name` property of the `LostItem` class, a `set` block checks if the value is empty or null.
* **Result:** If the user tries to add an item without a name, the system throws an exception and prevents the object creation.

### 3. Smart Status Logic
The application features an intelligent status assignment logic inside the `AddItem` method:
* **Lost (Red):** If the "Finder Name" is left empty, the system identifies the item as reported "Lost" but not yet found.
* **Found (Orange):** If a "Finder Name" is provided, the system marks the item as "Found".

### 4. Computed Properties (No Static Data)
* **Dynamic Time Calculation:** The property `DaysLost` is not stored as a simple number. Instead, it is a **read-only computed property** that dynamically calculates the difference between `DateTime.Now` and the `DateRecord`.
* **Visual Proof:** Sample data includes items recorded in the past (showing 5 days, 2 days), while newly added items show 0 days.

### 5. Method-Based Operations
Operations are not performed by simply changing public variables.
* **`MarkAsDelivered()`:** A specific method within the `LostItem` class handles the state transition, ensuring that the status change is encapsulated within the object logic (updates status to `Delivered` and color to `Green`).

---

## 🛠️ How to Test the Application

Please follow these steps to verify the features during the review:

1.  **Launch the Application:**
    * Notice the existing items. The "Days" column shows calculated values (e.g., 5 days), proving the dynamic date calculation.

2.  **Test Validation:**
    * Leave the "Item Name" empty.
    * Click **"ADD ITEM"**.
    * *Observation:* The system prevents the action and shows a validation error.

3.  **Test "Lost" Item Scenario (Red):**
    * Enter an Item Name (e.g., "Red Wallet") and Location.
    * **IMPORTANT:** Leave the "Finder Name" and "Phone" fields **EMPTY**.
    * Click **"ADD ITEM"**.
    * *Observation:* The item is added with a **Red** indicator, signifying it is lost and has no finder yet.

4.  **Test "Found" Item Scenario (Orange):**
    * Enter an Item Name (e.g., "Blue Book").
    * Enter a "Finder Name" (e.g., "Ali").
    * Click **"ADD ITEM"**.
    * *Observation:* The item is added with an **Orange** indicator, signifying it has been found by someone.

5.  **Test Method Execution (Green):**
    * Select any item from the list.
    * Click the **"MARK AS DELIVERED"** button.
    * *Observation:* The `MarkAsDelivered()` method is triggered, updating the status to "Delivered" and changing the color to **Green**.

---


