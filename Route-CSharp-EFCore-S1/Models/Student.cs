using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_CSharp_EFCore_S1.Models
{
    public class Student
    {
        [Key]
        public int ID { get; set; }

        [MaxLength(50)]
        public string FName { get; set; }

        [MaxLength(50)]
        public string LName { get; set; }

        public int Age { get; set; }

        [MaxLength(100)]
        public string Address { get; set; }

        public int Dept_Id { get; set; }

        [NotMapped]
        public string FullName => FName + " " + LName;
    }

}
