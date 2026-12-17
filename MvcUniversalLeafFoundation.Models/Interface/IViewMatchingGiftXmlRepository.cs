
    using System;
    using System.Collections.Generic;

    namespace MvcUniversalLeafFoundation.Models.Interface
    {

    
    public interface IViewMatchingGiftXmlRepository
    {

    MatchingGiftApprove InsertViewMatchingGiftApprove(int matchingGiftID);
    MatchingGiftApprove DeleteViewMatchingGiftApprove(int matchingGiftID);
    MatchingGiftLog InsertViewMatchingGiftLogXml(int matchingGiftID, string noteMessage);

    }
  

    }
  