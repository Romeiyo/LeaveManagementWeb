using LMS.Models;
using System;
using System.ComponentModel.DataAnnotations;


public enum LeaveStatus { Pending, Approved, Rejected }


public class LeaveRequest
{
    public int Id { get; set; }


    [Required]
    public string EmployeeId { get; set; } // FK to ApplicationUser.Id
    public ApplicationUser Employee { get; set; }


    [Required]
    public string LeaveType { get; set; }


    public DateTime DateApplied { get; set; }


    public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
}