using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Sost.d&apos;imposta: dati aggiuntivi percipienti
/// </summary>
[PrimaryKey("codditt", "pe_7codperc")]
[Table("d7percip")]
public partial class d7percip
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// codice  percipiente
    /// </summary>
    [Key]
    public int pe_7codperc { get; set; }

    /// <summary>
    /// 1=lavoro autonomo 2=provvigioni
    /// </summary>
    public short pe_7tipo { get; set; }

    /// <summary>
    /// numero anagrafica generale (se modExtANG = S, in ANAGEN)
    /// </summary>
    public int pe_7codanag { get; set; }

    /// <summary>
    /// Cod. fornitore (se modExtANG = N, in ANAGRA)
    /// </summary>
    public int pe_7conto { get; set; }

    /// <summary>
    /// codice causale ricorrente (tabella tabcaus)
    /// </summary>
    public short pe_7cdcau { get; set; }

    /// <summary>
    /// % cassa commercialisti
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pe_7percom { get; set; }

    /// <summary>
    /// % ritenuta d&apos;acconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pe_7perrit { get; set; }

    /// <summary>
    /// % imponibile sogg.rit.acc.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pe_7perimp { get; set; }

    /// <summary>
    /// codice tabella % contrib.previdenziale (tabella tabprev ancora da generare)
    /// </summary>
    public short pe_7tabpre { get; set; }

    /// <summary>
    /// % imponibile soggetto a contributo previdenziale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pe_7perpre { get; set; }

    /// <summary>
    /// numero codice di classificazione attivita&apos; (GLA tabella 1 delle istruzioni - fisse a programma)
    /// </summary>
    public short pe_7claatt { get; set; }

    /// <summary>
    /// codice altra forma assicurativa obbligatoria (GLA tabella 2 delle istruzioni - fisse a programma)
    /// </summary>
    public short pe_7codass { get; set; }

    /// <summary>
    /// eccedenza di versamento per l&apos;anno della denuncia (GLA)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pe_7ecced { get; set; }

    /// <summary>
    /// Codice Enasarco
    /// </summary>
    public short pe_7codenas { get; set; }
}
