using AppFitLife.Domain;
using AppFitLife.Domain.Interfaces;
using System.Net;
using System.Net.Mail;

namespace AppFitLife.Infrastructure.Data.Services
{
    public class ExercisePlanEmailObserver : IExercisePlanObserver
    {
        public void OnExercisePlanStatusChanged(ExercisePlan plan)
        {
            if (plan.Status == ExercisePlanStatus.Atrasado)
            {
                SendEmail(plan.User.Email, plan.Name);
            }
        }

        private void SendEmail(string toEmail, string planName)
        {
            using var client = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential("jro2funsal@gmail.com", "hrad wpvc undo ijxc"),
                EnableSsl = true,
            };

            var mail = new MailMessage("jro2funsal@gmail.com", toEmail)
            {
                Subject = "Plan de ejercicios atrasado",
                Body = $"tu plan de ejercicios \"{planName}\" esta atrasado. revisa tu agenda."
            };

            client.Send(mail);
        }

    }
}