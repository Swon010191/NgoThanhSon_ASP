using BKT2.Models;

namespace BKT2.Datas
{
    public class SeedData
    {
        public static List<Doctor> Doctors = new List<Doctor>(){
            new Doctor() { DoctorID=1, Name="sondoc",Specialty="chua benh", Experience=36, Patients = new List<Patient>() },
            new Doctor() { DoctorID=2, Name="sondoc2",Specialty="chua benh", Experience=36, Patients = new List<Patient>() },
            new Doctor() { DoctorID=3, Name="sondoc3",Specialty="chua benh", Experience=36, Patients = new List<Patient>() },
            new Doctor() { DoctorID=4, Name="sondoc4",Specialty="chua benh", Experience=36, Patients = new List<Patient>() },
            new Doctor() { DoctorID=5, Name="sondoc5",Specialty="chua benh", Experience=36, Patients = new List<Patient>() },
            new Doctor() { DoctorID=6, Name="sondoc6",Specialty="chua benh", Experience=36, Patients = new List<Patient>() },
            new Doctor() { DoctorID=7, Name="sondoc7",Specialty="chua benh", Experience=36, Patients = new List<Patient>() },
            new Doctor() { DoctorID=8, Name="sondoc8",Specialty="chua benh", Experience=36, Patients = new List<Patient>() },
            new Doctor() { DoctorID=9, Name="sondoc9",Specialty="chua benh", Experience=36, Patients = new List<Patient>() },
            new Doctor() { DoctorID=10, Name="sondoc10",Specialty="chua benh", Experience=36, Patients = new List<Patient>() },
            new Doctor() { DoctorID=11, Name="sondoc11",Specialty="chua benh", Experience=36, Patients = new List<Patient>() },
            new Doctor() { DoctorID=12, Name="sondoc12",Specialty="chua benh", Experience=36, Patients = new List<Patient>() },
            new Doctor() { DoctorID=13, Name="sondoc13",Specialty="chua benh", Experience=36, Patients = new List<Patient>() },
        };
        public static List<Patient> Patients = new List<Patient>()
        {
            new Patient() { PatientID=1,DoctorID=1 ,Name="sonbenhnhan", Phone="0383152622", Address="vietnamcity"},
            new Patient() { PatientID=2,DoctorID=2 ,Name="sonbenhnhan2", Phone="0383152622", Address="vietnamcity2"},
            new Patient() { PatientID=3,DoctorID=3 ,Name="sonbenhnhan3", Phone="0383152622", Address="vietnamcity3"},
            new Patient() { PatientID=4,DoctorID=4 ,Name="sonbenhnhan4", Phone="0383152622", Address="vietnamcity4"},
            new Patient() { PatientID=5,DoctorID=5 ,Name="sonbenhnhan", Phone="0383152622", Address="vietnamcity"},
            new Patient() { PatientID=6,DoctorID=6 ,Name="sonbenhnhan2", Phone="0383152622", Address="vietnamcity2"},
            new Patient() { PatientID=7,DoctorID=7 ,Name="sonbenhnhan3", Phone="0383152622", Address="vietnamcity3"},
            new Patient() { PatientID=8,DoctorID=8 ,Name="sonbenhnhan4", Phone="0383152622", Address="vietnamcity4"},
            new Patient() { PatientID=9,DoctorID=9 ,Name="sonbenhnhan", Phone="0383152622", Address="vietnamcity"},
            new Patient() { PatientID=10,DoctorID=10 ,Name="sonbenhnhan2", Phone="0383152622", Address="vietnamcity2"},
            new Patient() { PatientID=11,DoctorID=11 ,Name="sonbenhnhan3", Phone="0383152622", Address="vietnamcity3"},
            new Patient() { PatientID=12,DoctorID=12 ,Name="sonbenhnhan4", Phone="0383152622", Address="vietnamcity4"},
            new Patient() { PatientID=13,DoctorID=13 ,Name="sonbenhnhan", Phone="0383152622", Address="vietnamcity"},

        };

        static SeedData()
        {
            foreach (var doctor in Doctors)
            {
                doctor.Patients = Patients
                    .Where(Patients => Patients.DoctorID == Patients.PatientID)
                    .ToList();
            }
        }
    }
}


