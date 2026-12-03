namespace davaleba10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Doctor doctor = new Doctor();
            doctor.Fullname = "giorgi";
            doctor.Salary = 30m;
            doctor.Specialization = "pediatri";
            doctor.PatientsExamined = 26;

            doctor.ShowInfo();
            doctor.PerformDuty();
            Console.WriteLine(doctor.CalculateBonus());


            Nurse nurse = new Nurse();
            nurse.Fullname = "lasha";
            nurse.Salary = 24m;
            nurse.Departament = "...";
            nurse.ShiftsCompleted = 4;

            nurse.ShowInfo();
            nurse.PerformDuty();
            Console.WriteLine(nurse.CalculateBonus());

            Receptionist receptionist = new Receptionist();
            receptionist.Fullname = "nika";
            receptionist.Salary = 34m;
            receptionist.RegisteredPatients = 57;

            receptionist.ShowInfo();
            receptionist.PerformDuty();
            Console.WriteLine(receptionist.CalculateBonus());
        }
    }
}
