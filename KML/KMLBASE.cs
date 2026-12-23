using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GotoImgLocation.KML
{
    public abstract class KMLBASE
    {
        public object? ID { get; protected set; } = null;
        public abstract string ToKML(string tabs);
    }
    public class KMLLOOKAT : KMLBASE
    {
        public override string ToKML(string tabs)
        {
            throw new NotImplementedException();
        }
    }
}
