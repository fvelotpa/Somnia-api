using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("utente", "codditt")]
[Table("Z_R_PERS_UTENTE")]
public partial class Z_R_PERS_UTENTE
{
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string utente { get; set; } = null!;

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public int? colore { get; set; }
}
