using System;
using System.Threading.Tasks;

namespace AdIns.Template.Interface
{
    public interface ISequenceService
    {
        /// <summary>
        /// Increment MASTER_SEQUENCE.SEQ_NO for the given code and return the formatted number.
        /// </summary>
        Task<string> GenerateNo(string seqCode, string prefix, DateTime? date, int padLength = 5);
    }
}
