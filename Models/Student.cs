using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MyMvcApp.Models;

public class Student
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "กรุณาป้อนชื่อนักเรียน")]
    [DisplayName("ชื่อนักเรียน")]
    public string Name { get; set; }

    [DisplayName("คะแนนสอบ")]
    [Range(0, 100, ErrorMessage = "กรอกจำนวน 0 ถึง 100 เท่านั้น")]
    public int Score { get; set; }
}
