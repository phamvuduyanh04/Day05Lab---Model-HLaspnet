using Microsoft.AspNetCore.Mvc;
using System.Net.WebSockets;
using PvdaDay05Model.Models;

namespace PvdaDay05Model.Controllers
{
    public class PvdaMemberController : Controller
    {
        static List<PvdaMember> members = new List<PvdaMember>()
        {
            new PvdaMember { MemberId = Guid.NewGuid().ToString(), UserName = "Pvda", FullName = "Phạm Vũ Duy Anh", Password = "A123@12", Email = "bibeogaming234@gmail.com" },
            new PvdaMember { MemberId = Guid.NewGuid().ToString(), UserName = "tvanh",   FullName = "Trần Văn Anh",   Password = "B123@34", Email = "anhtran@gmail.com" },
            new PvdaMember { MemberId = Guid.NewGuid().ToString(), UserName = "nthao",   FullName = "Nguyễn Thị Thảo", Password = "C123@56", Email = "thaonguyen@gmail.com" },
            new PvdaMember { MemberId = Guid.NewGuid().ToString(), UserName = "pvnam",   FullName = "Phạm Văn Nam",   Password = "D123@78", Email = "nampham@gmail.com" },
            new PvdaMember { MemberId = Guid.NewGuid().ToString(), UserName = "ltmai",   FullName = "Lê Thị Mai",     Password = "E123@90", Email = "maile@gmail.com" }
        };
        public IActionResult Index()
        {
            // scaffolding

            return View(members);
        }
        // Get PvdaCreate
        public IActionResult PvdaCreate()
        {
            return View();
        }

        // POST PvdaCreate
        [HttpPost]
        public IActionResult PvdaCreate(PvdaMember model)
        {
            var member = new PvdaMember();
            member.MemberId = Guid.NewGuid().ToString();
            member.FullName = model.FullName;
            member.UserName = model.UserName;
            member.Password = model.Password;
            member.Email = model.Email;

            members.Add(member);

            return RedirectToAction("Index");
        }

        // Get PvdaEdit
        [HttpGet]
        public IActionResult PvdaEdit(string id)
        {
            var model = members.Where(x => x.MemberId == id).FirstOrDefault();
            return View(model);
        }
        [HttpPost]
        public IActionResult PvdaEdit(string id, PvdaMember model)
        {
            members.Where(x => x.MemberId == id).FirstOrDefault().FullName = model.FullName;
            members.Where(x => x.MemberId == id).FirstOrDefault().UserName = model.UserName;
            members.Where(x => x.MemberId == id).FirstOrDefault().Password = model.Password;
            members.Where(x => x.MemberId == id).FirstOrDefault().Email = model.Email;

            return RedirectToAction("Index");
        }

        // Details
        [HttpGet]
        public IActionResult PvdaDetails(string id)
        {
            var model = members.Where(x => x.MemberId == id).FirstOrDefault();
            return View(model);
        }

        // PvdaDelete
        [HttpGet]
        public IActionResult PvdaDelete(string id)
        {
            var model = members.Where(x => x.MemberId == id).FirstOrDefault();
            return View(model);
        }
        [HttpPost]
        public IActionResult PvdaDelete(string id, PvdaMember model)
        {
            // Tìm thành viên theo MemberId
            var member = members.FirstOrDefault(m => m.MemberId == id);
            if (member != null)
            {
                members.Remove(member); // Xóa khỏi danh sách
            }
            return RedirectToAction("Index");
        }
        public IActionResult PvdaGetMember()
        {
            var t vcMember = new PvdaMember();
            pvdaMember.MemberId = Guid.NewGuid().ToString();
            pvdaMember.UserName = "Pvda";
            pvdaMember.FullName = "Phạm Vũ Duy Anh";
            pvdaMember.Password = "A123@12";
            pvdaMember.Email = "bibeogaming234@gmail.com";

            ViewBag.PvdaMember = PvdaMember;

            return View();
        }

        public IActionResult PvdaGetMembers()
        {
            return View(members);
        }
    }
}
