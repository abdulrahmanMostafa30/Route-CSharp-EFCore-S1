using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_CSharp_EFCore_S1.Models
{
    [PrimaryKey(nameof(Stud_ID), nameof(Course_ID))]
    public class Stud_Course
    {
        public int Stud_ID { get; set; }

        public int Course_ID { get; set; }

        [MaxLength(5)]
        public string Grade { get; set; }
    }
}
