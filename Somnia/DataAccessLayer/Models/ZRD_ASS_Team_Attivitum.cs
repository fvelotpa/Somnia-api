using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ID", "IDATT")]
public partial class ZRD_ASS_Team_Attivitum
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int ID { get; set; }

    [Key]
    public int IDATT { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Utente { get; set; } = null!;
}
