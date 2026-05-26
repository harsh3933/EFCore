using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EFCore.Models;

public partial class Student
{
    [Key]
    public int Id { get; set; }

    [Column(" Student_Name")]
    [StringLength(20)]
    [Unicode(false)]
    public string StudentName { get; set; } = null!;

    [Column(" Student_Gender")]
    [StringLength(20)]
    [Unicode(false)]
    public string StudentGender { get; set; } = null!;

    public int Age { get; set; }

    [Column("Roll_No")]
    public int RollNo { get; set; }
}
