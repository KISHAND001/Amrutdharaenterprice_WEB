using System.ComponentModel.DataAnnotations;
namespace Amrutdhara.API.Models;
public class ContactRequest {
 [Required, StringLength(100)] public string FullName {get;set;}="";
 [Required, EmailAddress] public string Email {get;set;}="";
 [Phone] public string? Phone {get;set;}
 [Required, StringLength(150)] public string Subject {get;set;}="";
 [Required, StringLength(2000)] public string Message {get;set;}="";
}
