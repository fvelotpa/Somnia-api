using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ID")]
[Table("ZRT_ASS_PermessiUtenti")]
public partial class ZRT_ASS_PermessiUtenti
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int ID { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Utente { get; set; } = null!;

    public int IDTIPATT { get; set; }

    public int Valore { get; set; }
}
