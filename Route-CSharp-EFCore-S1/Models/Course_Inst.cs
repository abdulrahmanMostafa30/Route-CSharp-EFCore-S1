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
    [PrimaryKey(nameof(Inst_ID), nameof(Course_ID))]
    public class Course_Inst
    {
        public int Inst_ID { get; set; }

        public int Course_ID { get; set; }

        [MaxLength(100)]
        public string Evaluate { get; set; }
    }
}
