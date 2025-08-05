namespace ListService.Model
{
    public class ListModel
    {
        public int ListID { get; set; }
        public string ListTittle { get; set; }
        public string ListDescription { get; set; }
        public bool IsDone { get; set; }
        public DateTime ExpriteTime { get; set; }
        public int UserId { get; set; }
        public ListModel(int listID, string listTittle, string listDescription, bool isDone, DateTime expriteTime, int userId)
        {
            ListID = listID;
            ListTittle = listTittle;
            ListDescription = listDescription;
            IsDone = isDone;
            ExpriteTime = expriteTime;
            UserId = userId;
        }
        public ListModel()
        {
        }
    }
}
