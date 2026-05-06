using Library.Data;
using Library.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly LibraryDbContext _context;
        public MemberRepository(LibraryDbContext _context)
        {
            this._context = _context;
        }

        public List<Entities.Member> GetAll()
            => _context.Members.ToList();
        public Entities.Member Get(int id)
            => _context.Members
            .FirstOrDefault(m => m.Id == id);

        public int Create(Entities.Member member)
        {
            _context.Members.Add(member);
            _context.SaveChanges();
            return member.Id;
        }

        public void Update(Entities.Member member)
        {
            _context.Members.Update(member);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            Entities.Member member = _context.Members.Find(id);
            if (member == null) return;
            _context.Members.Remove(member);
            _context.SaveChanges();
        }
    }
}