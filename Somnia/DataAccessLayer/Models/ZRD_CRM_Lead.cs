using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "codlead")]
public partial class ZRD_CRM_Lead
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int codlead { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? descr1 { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? indir { get; set; }

    [StringLength(9)]
    [Unicode(false)]
    public string? cap { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? citta { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? prov { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? regione { get; set; }

    [StringLength(16)]
    [Unicode(false)]
    public string? codfis { get; set; }

    [StringLength(11)]
    [Unicode(false)]
    public string? pariva { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? telefono { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? cellulare { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? fax { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? email { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? website { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? contatt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? datacre { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ultagg { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? utente { get; set; }

    public short? zona { get; set; }

    public short? categ { get; set; }

    public short? agente { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? banc1 { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string? banc2 { get; set; }

    public int? abi { get; set; }

    public int? cab { get; set; }

    [Unicode(false)]
    public string? note_Le { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? stato_Naz { get; set; }

    public int? statoLeads { get; set; }

    public int? conto { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? siglaric { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string? TipoCli { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DatiAgg { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CODGaranzia { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? campo1 { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? campo2 { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? campo3 { get; set; }

    public int? excodlead { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dataCanc { get; set; }

    [Unicode(false)]
    public string? ARTICOLOACQ { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Data_ACQ { get; set; }

    public short? listino { get; set; }

    public short? clascon { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? privacy { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CTR_TEL { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Data_nascita { get; set; }

    public int? CodAge { get; set; }
}
