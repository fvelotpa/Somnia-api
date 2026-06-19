using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "utente")]
[Table("ZRT_UTENTI_DATI")]
public partial class ZRT_UTENTI_DATI
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string utente { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? descrizione { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Interno { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? telefono { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? cellulare { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? email { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? uteemail { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? pwemail { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? SMTP { get; set; }

    public int? porta { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? SSL { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tipinv { get; set; }

    public int? CRMGrup { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? VisEmail { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Calendar { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? utegoogle { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? pwgoogle { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? uri { get; set; }

    public int? ASSGrup { get; set; }

    public int? FlUteAss { get; set; }
}
