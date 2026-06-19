using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Storico matricole per conto
/// </summary>
[PrimaryKey("codditt", "rls_codart", "rls_matric", "rls_datagg")]
[Table("nnmatricssto")]
public partial class nnmatricssto
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod articolo del prodotto
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string rls_codart { get; set; } = null!;

    /// <summary>
    /// matricola/rilascio
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string rls_matric { get; set; } = null!;

    /// <summary>
    /// Data decorrenza/aggiornamento
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime rls_datagg { get; set; }

    /// <summary>
    /// Data scadenza/fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rls_datscad { get; set; }

    /// <summary>
    /// codice cliente
    /// </summary>
    public int rls_conto { get; set; }

    /// <summary>
    /// cod. indirizzo/ubicazione/installazione del prodotto
    /// </summary>
    public int rls_coddest { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? rls_note { get; set; }
}
