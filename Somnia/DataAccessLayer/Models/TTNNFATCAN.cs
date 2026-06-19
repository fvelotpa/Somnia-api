using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("nnf_numcontr", "nnf_rinnid", "nnf_fattid", "codditt", "instid")]
[Table("TTNNFATCAN")]
public partial class TTNNFATCAN
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// numero contratto
    /// </summary>
    [Key]
    public int nnf_numcontr { get; set; }

    /// <summary>
    /// id rinnovo
    /// </summary>
    [Key]
    public int nnf_rinnid { get; set; }

    /// <summary>
    /// id. fattura (progressivo)
    /// </summary>
    [Key]
    public int nnf_fattid { get; set; }

    /// <summary>
    /// data fattura
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnf_datafat { get; set; }

    /// <summary>
    /// data decorrenza attuale del canone fatturato (datini)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnf_datadec { get; set; }

    /// <summary>
    /// data scadenza ( attuale del canone fatturato) (datfin)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? nnf_datascad { get; set; }

    /// <summary>
    /// percorso file doc/pdf associato (per ora no..)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? nnf_pathfile { get; set; }

    /// <summary>
    /// data ultima operazione di modifica/inserimento (agg in automatico al salvataggio)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime nnf_ultagg { get; set; }

    /// <summary>
    /// nome operatore ultimo
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string nnf_opnome { get; set; } = null!;

    /// <summary>
    /// tipo record fattura
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string nnf_tipork { get; set; } = null!;

    /// <summary>
    /// anno fattura
    /// </summary>
    public short nnf_anno { get; set; }

    /// <summary>
    /// serie fattura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string nnf_serie { get; set; } = null!;

    /// <summary>
    /// n. fattura
    /// </summary>
    public int nnf_numdoc { get; set; }
}
