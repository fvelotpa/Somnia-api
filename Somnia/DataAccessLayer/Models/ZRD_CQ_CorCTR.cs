using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("CODDITT", "IDCORCTR", "IDTESCTR")]
[Table("ZRD_CQ_CorCTR")]
public partial class ZRD_CQ_CorCTR
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string CODDITT { get; set; } = null!;

    [Key]
    public int IDCORCTR { get; set; }

    [Key]
    public int IDTESCTR { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Matricola { get; set; }

    public int? MatricolaNum { get; set; }

    public bool? Conforme { get; set; }

    public int? IDOperatore { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Giudizio { get; set; }

    [Unicode(false)]
    public string? Note { get; set; }
}
