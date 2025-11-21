using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;   // <- BẮT BUỘC để Include hoạt động
using Th14_11.Data;
using Th14_11.Models;

public class LearnerController : Controller
{
    private readonly SchoolContext _context;

    public LearnerController(SchoolContext context)
    {
        _context = context;
    }

    // GET: Learner

    private int pageSize = 3;

    public IActionResult Index(int? mid)
    {
        var learners = (IQueryable<Learner>)_context.Learners
            .Include(m => m.Major);

        if (mid != null)
        {
            learners = (IQueryable<Learner>)_context.Learners
                .Where(l => l.MajorID == mid)
                .Include(m => m.Major);
        }
        int pageNum = (int)Math.Ceiling(learners.Count() / (float)pageSize);
        ViewBag.pageNum = pageNum;
        var result = learners.Take(pageSize).ToList();
        return View(result);
    }


    public IActionResult LearnerByMajorID(int mid)
    {
        var learners = _context.Learners
            .Where(l  => l.MajorID == mid)
            .Include(m  => m.Major).ToList();
        return PartialView("LearnerTable", learners);
    }
    // GET: Learner/Create
    public IActionResult Create()
    {
        ViewBag.MajorID = new SelectList(_context.Majors, "MajorID", "MajorName");
        return View(new Learner());
    }

    // POST: Learner/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Learner learner)
    {
        if (ModelState.IsValid)
        {
            _context.Learners.Add(learner);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.MajorID = new SelectList(_context.Majors, "MajorID", "MajorName", learner.MajorID);
        return View(learner);
    }

    // GET: Learner/Edit
    public IActionResult Edit(int id)
    {
        var learner = _context.Learners.Find(id);
        if (learner == null) return NotFound();

        ViewBag.MajorID = new SelectList(_context.Majors, "MajorID", "MajorName", learner.MajorID);
        return View(learner);
    }

    // POST: Learner/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Learner learner)
    {
        if (ModelState.IsValid)
        {
            _context.Learners.Update(learner);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.MajorID = new SelectList(_context.Majors, "MajorID", "MajorName", learner.MajorID);
        return View(learner);
    }

    // GET: Learner/Delete
    public IActionResult Delete(int id)
    {
        var learner = _context.Learners
            .Include(x => x.Major)   
            .FirstOrDefault(x => x.LearnerID == id);

        if (learner == null) return NotFound();

        return View(learner);
    }

    // POST: Learner/Delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var learner = _context.Learners.Find(id);
        if (learner != null)
        {
            _context.Learners.Remove(learner);
            _context.SaveChanges();
        }
        return RedirectToAction(nameof(Index));
    }
    public IActionResult LearnerFilter(int? mid, string? keyword, int? pageIndex)
    {
        // lấy toàn bộ learners trong dbset chuyển về IQueryable< Learner > để query
        var learners = (IQueryable<Learner>)_context.Learners;

        // lấy chỉ số trang, nếu chỉ số trang null thì gán mặc định bằng 1
        int page = (int)(pageIndex == null || pageIndex <= 0 ? 1 : pageIndex);

        // nếu có mid thì lọc learner theo mid (chuyên ngành)
        if (mid != null)
        {
            // lọc
            learners = learners.Where(l => l.MajorID == mid);

            // gửi mid về view để ghi lại trên nav – phân trang
            ViewBag.mid = mid;
        }

        // nếu có keyword thì tìm kiếm theo tên
        if (keyword != null)
        {
            // tìm kiếm
            learners = learners.Where(l => l.FirstMidName.ToLower()
                                           .Contains(keyword.ToLower()));

            // gửi keyword về view để ghi trên nav – phân trang
            ViewBag.keyword = keyword;
        }

        // tính số trang
        int pageNum = (int)Math.Ceiling(learners.Count() / (float)pageSize);

        // gửi số trang về view để hiển thị nav – trang
        ViewBag.pageNum = pageNum;

        // chọn dữ liệu trong trang hiện tại
        var result = learners.Skip(pageSize * (page - 1))
                             .Take(pageSize)
                             .Include(m => m.Major);

        return PartialView("LearnerTable", result);
    }


}
