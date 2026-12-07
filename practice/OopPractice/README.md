# Task 3: C# and OOP Practice (Console App)

Here are the definitions and real examples from my code for the 4 core pillars of Object-Oriented Programming (OOP):

### 1. Abstraction

* **Definition:** Hiding complex implementation details from the user and only showing the essential features.

* **Code Example:** The `LibraryItem` class is marked as `abstract`. We cannot create a generic item directly; we only create specific objects like `Book` or `Dvd` while hiding the shared background data setup.

### 2. Encapsulation

* **Definition:** Restricting direct access to an object's internal data fields and protecting them using secure properties with getter/setter filters.

* **Code Example:** The fields `_title` and `_genre` are kept strictly `private`. They can only be accessed or modified via the public `Title` property, which securely throws an error if an empty name is supplied.

### 3. Inheritance

* **Definition:** Allowing a child class to inherit all the properties and methods of a parent class to reuse code without repeating it.

* **Code Example:** Both the `Book` class and the `Dvd` class use the syntax `: base(...)` to inherit data fields directly from the parent `LibraryItem` class.

### 4. Polymorphism

* **Definition:** The ability for different classes to respond to the exact same method call in their own unique way.

* **Code Example:** The parent class has a `virtual void PrintDetails()` method. Both `Book` and `Dvd` use the `override` keyword to execute their own unique print styles when run inside the generic `foreach` printing loop.