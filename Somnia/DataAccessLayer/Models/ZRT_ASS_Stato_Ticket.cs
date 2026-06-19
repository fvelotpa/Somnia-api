using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "IDStato")]
[Table("ZRT_ASS_Stato_Ticket")]
public partial class ZRT_ASS_Stato_Ticket
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int IDStato { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? Stato { get; set; }

    public int? colore { get; set; }
}
