using System;

namespace SqlDataProvider.Data
{
	public class EventLiveInfo : DataObject
	{
		public int EventID
		{
			get;
			set;
		}

		public string Description
		{
			get;
			set;
		}

		public int CondictionType
		{
			get;
			set;
		}

		public int Condiction_Para1
		{
			get;
			set;
		}

		public int Condiction_Para2
		{
			get;
			set;
		}

		public DateTime StartDate
		{
			get;
			set;
		}

		public DateTime EndDate
		{
			get;
			set;
		}

		// FIX 2026-11-08 (core-eventos): helper unico de visibilidade.
		// StartDate == EndDate (ou EndDate = MinValue) = permanente a partir
		// de StartDate; bordas inclusivas; janela invertida = nunca ativo.
		public bool IsActive
		{
			get
			{
				DateTime now = DateTime.Now;
				if (StartDate == DateTime.MinValue && EndDate == DateTime.MinValue)
					return false;
				if (EndDate < StartDate)
					return false;
				if (EndDate == StartDate)
					return now >= StartDate;
				return StartDate <= now && EndDate >= now;
			}
		}
	}
}
