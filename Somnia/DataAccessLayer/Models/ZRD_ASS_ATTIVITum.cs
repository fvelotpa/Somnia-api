using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "IDATT")]
[Table("ZRD_ASS_ATTIVITA")]
public partial class ZRD_ASS_ATTIVITum
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int IDATT { get; set; }

    public int? IDTIK { get; set; }

    public int? TipoAtt { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? Oggetto { get; set; }

    [Unicode(false)]
    public string? Descrizione { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Data { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Utente { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Responsabile { get; set; }

    public int? UtentiTeam { get; set; }

    public int? IDStatoTik { get; set; }

    public int? IDStatoAtt { get; set; }

    public int? Priorita { get; set; }

    public int? GeneraMail { get; set; }
}
