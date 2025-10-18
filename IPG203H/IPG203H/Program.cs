using System;
using System.Collections.Generic;
using System.Linq;


namespace IPG203H
{
    
    namespace HospitalManagementSystem
    {
        // Interface for hospital entities
        public interface IHospitalEntity
        {
            void DisplayInfo();
        }

        // Abstract base class for all people in the hospital (Patient, Doctor, Nurse, Administrator)
        public abstract class Person : IHospitalEntity
        {
            private int _id;
            private string _name;
            private int _age;

            public int Id
            {
                get { return _id; }
                private set { _id = value; }
            }

            public string Name
            {
                get { return _name; }
                set { _name = value; }
            }

            public int Age
            {
                get { return _age; }
                set { _age = value; }
            }

            public Person(int id, string name, int age)
            {
                Id = id;
                Name = name;
                Age = age;
            }

            public void DisplayInfo()
            {
                Console.WriteLine($"ID: {Id}, Name: {Name}, Age: {Age}");
            }

            // Abstract method to calculate costs/salaries, adapted for hospital context
            public abstract decimal CalculateFinancialImpact();
        }

        // Represents a Patient in the hospital
        public class Patient : Person
        {
            public string Diagnosis { get; set; }
            public decimal BillAmount { get; set; }

            public Patient(int id, string name, int age, string diagnosis, decimal billAmount)
                : base(id, name, age)
            {
                Diagnosis = diagnosis;
                BillAmount = billAmount;
            }

            public override decimal CalculateFinancialImpact()
            {
                // For patients, this returns their bill amount (revenue for the hospital)
                return BillAmount;
            }

            public new void DisplayInfo()
            {
                base.DisplayInfo();
                Console.WriteLine($"  Diagnosis: {Diagnosis}, Bill: {BillAmount:C}");
            }
        }

        // Represents a Doctor in the hospital
        public class Doctor : Person
        {
            public string Specialty { get; set; }
            public decimal Salary { get; set; }

            public Doctor(int id, string name, int age, string specialty, decimal salary)
                : base(id, name, age)
            {
                Specialty = specialty;
                Salary = salary;
            }

            public override decimal CalculateFinancialImpact()
            {
                // For doctors, this returns their salary (expense for the hospital)
                return -Salary; // Negative to represent an expense
            }

            public new void DisplayInfo()
            {
                base.DisplayInfo();
                Console.WriteLine($"  Specialty: {Specialty}, Salary: {Salary:C}");
            }
        }

        // Represents a Nurse in the hospital
        public class Nurse : Person
        {
            public string Department { get; set; }
            public decimal Salary { get; set; }

            public Nurse(int id, string name, int age, string department, decimal salary)
                : base(id, name, age)
            {
                Department = department;
                Salary = salary;
            }

            public override decimal CalculateFinancialImpact()
            {
                // For nurses, this returns their salary (expense for the hospital)
                return -Salary; // Negative to represent an expense
            }

            public new void DisplayInfo()
            {
                base.DisplayInfo();
                Console.WriteLine($"  Department: {Department}, Salary: {Salary:C}");
            }
        }

        // Represents an Administrator in the hospital
        public class Administrator : Person
        {
            public string Role { get; set; }
            public decimal Salary { get; set; }

            public Administrator(int id, string name, int age, string role, decimal salary)
                : base(id, name, age)
            {
                Role = role;
                Salary = salary;
            }

            public override decimal CalculateFinancialImpact()
            {
                // For administrators, this returns their salary (expense for the hospital)
                return -Salary; // Negative to represent an expense
            }

            public new void DisplayInfo()
            {
                base.DisplayInfo();
                Console.WriteLine($"  Role: {Role}, Salary: {Salary:C}");
            }
        }

        // Registry to manage all hospital entities
        public class HospitalRegistry
        {
            public List<Person> HospitalEntities { get; private set; }
            public static int TotalEntitiesCount { get; private set; }

            public HospitalRegistry()
            {
                HospitalEntities = new List<Person>();
            }

            static HospitalRegistry()
            {
                TotalEntitiesCount = 0;
            }

            public void AddEntity(Person entity)
            {
                HospitalEntities.Add(entity);
                OnEntityAdded(entity);
                TotalEntitiesCount++;
            }

            public delegate void EntityAddedEventHandler(object sender, EntityAddedEventArgs e);
            public event EntityAddedEventHandler EntityAdded;

            protected virtual void OnEntityAdded(Person entity)
            {
                EntityAdded?.Invoke(this, new EntityAddedEventArgs(entity));
            }

            public void DisplayAllEntitiesInfo()
            {
                Console.WriteLine("\n--- Hospital Entities ---");
                foreach (var entity in HospitalEntities)
                {
                    entity.DisplayInfo(); // Polymorphism in action
                }
                Console.WriteLine("--------------------------");
            }

            public decimal CalculateTotalFinancialImpact()
            {
                decimal totalImpact = 0;
                foreach (var entity in HospitalEntities)
                {
                    totalImpact += entity.CalculateFinancialImpact(); // Polymorphism in action
                }
                return totalImpact;
            }
        }

        // Event arguments for when an entity is added to the registry
        public class EntityAddedEventArgs : EventArgs
        {
            public Person AddedEntity { get; }

            public EntityAddedEventArgs(Person addedEntity)
            {
                AddedEntity = addedEntity;
            }
        }

        // Static class for validation, adapted for hospital context
        public static class Validator
        {
            public static bool IsValidName(string name)
            {
                return !string.IsNullOrWhiteSpace(name) && name.Length > 2;
            }

            public static bool IsValidAge(int age)
            {
                return age >= 0 && age <= 120; // Patients can be 0 years old, max age extended
            }

            public static bool IsValidBillAmount(decimal amount)
            {
                return amount >= 0;
            }

            public static bool IsValidSalary(decimal salary)
            {
                return salary >= 0;
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("Starting Hospital Management System Demo...");

                // Initialize Hospital Registry
                HospitalRegistry registry = new HospitalRegistry();

                // Subscribe to the EntityAdded event
                registry.EntityAdded += OnEntityAdded;

                // --- Demonstrate Abstraction, Encapsulation, Inheritance, and Polymorphism ---

                // Create instances of different Person types for the hospital
                if (Validator.IsValidName("Ahmed") && Validator.IsValidAge(35) && Validator.IsValidSalary(12000m))
                {
                    Doctor doctor1 = new Doctor(1001, "Ahmed", 35, "Cardiology", 12000.00m);
                    registry.AddEntity(doctor1);
                }

                if (Validator.IsValidName("Fatima") && Validator.IsValidAge(28) && Validator.IsValidSalary(5000m))
                {
                    Nurse nurse1 = new Nurse(2001, "Fatima", 28, "Emergency", 5000.00m);
                    registry.AddEntity(nurse1);
                }

                if (Validator.IsValidName("Khaled") && Validator.IsValidAge(40) && Validator.IsValidSalary(8000m))
                {
                    Administrator admin1 = new Administrator(3001, "Khaled", 40, "Hospital Director", 8000.00m);
                    registry.AddEntity(admin1);
                }

                if (Validator.IsValidName("Layla") && Validator.IsValidAge(5) && Validator.IsValidBillAmount(1500m))
                {
                    Patient patient1 = new Patient(4001, "Layla", 5, "Fever", 1500.00m);
                    registry.AddEntity(patient1);
                }

                Patient patient2 = new Patient(4002, "Omar", 60, "Diabetes", 3200.50m);
                registry.AddEntity(patient2);

                // Display all entities using polymorphism
                registry.DisplayAllEntitiesInfo();

                // Calculate total financial impact (revenue - expenses) using polymorphism
                decimal totalFinancialImpact = registry.CalculateTotalFinancialImpact();
                Console.WriteLine($"\nTotal Hospital Financial Impact (Revenue - Expenses): {totalFinancialImpact:C}");

                // --- Demonstrate Static Class and Static Property ---
                Console.WriteLine($"\nTotal entities registered in the hospital: {HospitalRegistry.TotalEntitiesCount}");

                // --- Demonstrate Encapsulation (Id is private set) ---
                Console.WriteLine($"\nPatient2 ID (read-only after creation): {patient2.Id}");

                Console.WriteLine("\nDemo Complete.");
            }

            // Event handler for EntityAdded event
            static void OnEntityAdded(object sender, EntityAddedEventArgs e)
            {
                Console.WriteLine($"[EVENT] New entity added: {e.AddedEntity.Name} (ID: {e.AddedEntity.Id})");
            }
        }
    }


}
