# 📝 NoteApp (Desktop Note-Taking Application)

This project was developed as part of the **Object-Oriented Programming (OOP)** course at **Fırat University, Software Engineering Department**. The application is a clean, lightweight desktop note-taking platform featuring structured local data persistence via file serialization.

---

## 🎓 Student Information

* **Name & Surname:** Esra Gürbüz
* **Student ID:** 230543001
* **University:** Fırat University
* **Department:** Software Engineering (Sophomore / 2nd Year)

---

## 🚀 Architectural & OOP Highlights

This application avoids "Spaghetti Code" by segregating components into decoupled, dedicated architectural layers following production-ready standards:

* **Abstraction & Interfaces (`INoteService`):** Core business logic operations are abstracted through interfaces, enforcing a strict contract and allowing the data persistence layer to be swapped seamlessly.
* **Dependency Inversion (Loose Coupling):** The presentation layer (`MainForm`) relies exclusively on the `INoteService` abstraction rather than concrete implementations, preventing rigid class dependencies.
* **Encapsulation:** The `Note` data model encapsulates standard domain properties (`Guid`, `Title`, `Content`, and timestamps) using C# auto-implemented properties with controlled read/write access.
* **Serialization (File I/O):** Data persistence is achieved via robust state serialization using the `System.Text.Json` library to safely store, update, and read structured JSON data directly on local storage.
* **Event-Driven Programming:** The UI layer operates entirely on an asynchronous event-driven model, natively capturing user actions (clicks, index changes, form loading) via specialized WinForms Event Handlers.

---

## 📁 Directory Structure

The solution is divided into four distinct modules to achieve a clear separation of concerns:

```text
NoteApp/
│
├── Core/
│   └── Interfaces/
│       └── INoteService.cs     # Abstract business contracts and CRUD definitions
│
├── Models/
│   └── Note.cs                 # Domain data structure encapsulating note properties
│
├── Services/
│   └── JsonNoteService.cs      # File I/O & System.Text.Json concrete implementation
│
└── UI/
    ├── MainForm.cs             # Presentation layer UI and Event-Driven logic
    └── Program.cs              # Application bootstrapper and main entry point
```

## 🛠️ Tech Stack & Dependencies

* **Language:** C#
* **Framework:** .NET Framework / .NET Modern Core Ecosystem
* **User Interface:** Windows Forms (WinForms)
* **Dependencies:** `System.Text.Json` (Managed via NuGet Package Manager)
* **IDE:** Visual Studio

---

## 🔧 Installation & Setup

1. Clone this repository to your local machine:
   ```bash
   git clone [https://github.com/your-username/NoteApp.git](https://github.com/your-username/NoteApp.git)
   ```

2. Open the `NoteApp.sln` solution file in **Visual Studio**.
3. Restore the NuGet packages (the IDE will automatically fetch and restore `System.Text.Json`).
4. Build the project using `Ctrl + Shift + B` to ensure all dependencies are linked.
5. Press `F5` or click the green **Start** button to launch the desktop application.

---
*Developed for educational purposes as a technical OOP portfolio milestone.*
