using hak_veri.Absract;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hak_Model.Data
{
    public class SMQuestion : Base
    {
      
        public string QuestionText { get; set; }
        public string Detail { get; set; }
        public string AnsweredVideoLink { get; set; }
        public DateTime? AnsweredDate { get; set; }
        public int PlatformId { get; set; }
        public virtual SMQuestionPlatform plat { get; set; }
        public int UserId { get; set; }
        public virtual User kullanan { get; set; }
        public int TypeId { get; set; }
        public virtual SMQuestionTypes tip { get; set; }
        public string SocialUserName { get; set; }

        public Enum.durum durumu { get; set; }
    }
    }

