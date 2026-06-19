using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "IDTIK")]
[Table("ZRD_ASS_TICKET")]
public partial class ZRD_ASS_TICKET
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int IDTIK { get; set; }

    public int IDStato { get; set; }

    public int? CodCli { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? Cliente { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? Modello { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? Oggetto { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? Tipo { get; set; }

    public int? Priorita { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Utente { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Responsabile { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataApertura { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataChiusura { get; set; }

    public int? TmpRichiesto { get; set; }

    public int? Esito { get; set; }

    [Unicode(false)]
    public string? NoteEsito { get; set; }
}
