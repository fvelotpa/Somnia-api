using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("ZRT_CQ_TipiCTR")]
public partial class ZRT_CQ_TipiCTR
{
    [Key]
    public int IDTPCTR { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string Descrizione { get; set; } = null!;
}
