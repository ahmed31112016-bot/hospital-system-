using System;
using System.Collections.Generic;
class Patient
{
    public int Id;
    public string Name;
    public int Age;

    public Patient(int id, string name, int age)
    {
        Id = id;
        Name = name;
        Age = age;
    }
}
class Appointment
{
    public Patient patient;
    public string DoctorName;
    public string Date;

    public Appointment(Patient p, string doctor, string date)
    {
        patient = p;
        DoctorName = doctor;
        Date = date;
    }
}



class Hospital
{
    List<Patient> patients = new List<Patient>();
    List<Appointment> appointments = new List<Appointment>();

    public void AddPatient(int id, string name, int age)
    {
        Patient p = new Patient(id, name, age);
        patients.Add(p);
        Console.WriteLine("Patient added successfully.");
    }

    public void BookAppointment(int id, string doctor, string date)
    {
        foreach (Patient p in patients)
        {
            if (p.Id == id)
            {
                Appointment a = new Appointment(p, doctor, date);
                appointments.Add(a);
                Console.WriteLine("Appointment booked.");
                return;
            }
        }

        Console.WriteLine("Patient not found.");
    }

    public void ShowAppointments()
    {
        if (appointments.Count == 0)
        {
            Console.WriteLine("No appointments yet.");
            return;
        }

        foreach (Appointment a in appointments)
        {
            Console.WriteLine("Patient: " + a.patient.Name +
                              " | Doctor: " + a.DoctorName +
                              " | Date: " + a.Date);
        }
    }
}


class system
{
    static void Main(string[] args)
    {
        Hospital hospital = new Hospital();
        int n;

        do
        {
            Console.WriteLine("\nhospital System");
            Console.WriteLine("\nwelcom");
            Console.WriteLine("1- add patient");
            Console.WriteLine("2- book appointment");
            Console.WriteLine("3- show appointments");
            Console.WriteLine("0- exit");
            Console.Write("enter choice: ");

            n = int.Parse(Console.ReadLine());

            if (n == 1)
            {
                Console.Write("enter iD: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("enter Nname: ");
                string name = Console.ReadLine();

                Console.Write("enter age: ");
                int age = int.Parse(Console.ReadLine());

                hospital.AddPatient(id, name, age);
            }
            else if (n == 2)
            {
                Console.Write("enter patient ID: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("enter doctor name: ");
                string doctor = Console.ReadLine();

                Console.Write("enter date: ");
                string date = Console.ReadLine();

                hospital.BookAppointment(id, doctor, date);
            }
            else if (n == 3)
            {
                hospital.ShowAppointments();
            }

        } while (n != 0);

        Console.WriteLine("Program ended.");
    }
}