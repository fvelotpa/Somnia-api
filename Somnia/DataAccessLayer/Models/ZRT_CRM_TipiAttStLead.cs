using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("ID", "CodTipo")]
[Table("ZRT_CRM_TipiAttStLead")]
public partial class ZRT_CRM_TipiAttStLead
{
    [Key]
    public int ID { get; set; }

    [Key]
    public int CodTipo { get; set; }

    public int? StatoLead { get; set; }
}
