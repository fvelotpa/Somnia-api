using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "CodCli")]
[Table("ZRD_ASS_Clienti")]
public partial class ZRD_ASS_Clienti
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int CodCli { get; set; }

    [Unicode(false)]
    public string? Note { get; set; }
}
