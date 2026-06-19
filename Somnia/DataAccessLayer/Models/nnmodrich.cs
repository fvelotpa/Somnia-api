using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "nnm_codrich", "nnm_codtaco", "nnm_codartp", "nnm_codart")]
[Table("nnmodrich")]
public partial class nnmodrich
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice gruppo ricambi
    /// </summary>
    [Key]
    public short nnm_codrich { get; set; }

    /// <summary>
    /// Descrizione gruppo ricambi
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string nnm_desrich { get; set; } = null!;

    /// <summary>
    /// Cod. tipo attività (tabtaco). se 0 utilizzabile in tutti i tipi di attività
    /// </summary>
    [Key]
    public short nnm_codtaco { get; set; }

    /// <summary>
    /// Codice articolo a cui si riferisce il ricambio
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string nnm_codartp { get; set; } = null!;

    /// <summary>
    /// Codice articolo ricambio
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string nnm_codart { get; set; } = null!;

    /// <summary>
    /// descr. articolo
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string nnm_descr { get; set; } = null!;

    /// <summary>
    /// descr. articolo (2. a parte)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? nnm_desint { get; set; }

    /// <summary>
    /// Note articolo
    /// </summary>
    [Unicode(false)]
    public string? nnm_note { get; set; }

    /// <summary>
    /// quant prevista costo (anche zero)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal nnm_quant { get; set; }
}
