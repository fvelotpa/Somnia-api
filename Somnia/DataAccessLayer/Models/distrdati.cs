using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Elenco tabella con dati da distribuire, per release di db
/// </summary>
[PrimaryKey("dd_sw", "dd_maior", "dd_minor", "dd_pers", "dd_nometab")]
[Table("distrdati")]
public partial class distrdati
{
    /// <summary>
    /// prodotto (Business, Comune, ecc)
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string dd_sw { get; set; } = null!;

    /// <summary>
    /// rel. database (maior)
    /// </summary>
    [Key]
    public short dd_maior { get; set; }

    /// <summary>
    /// rel. database (minor)
    /// </summary>
    [Key]
    public short dd_minor { get; set; }

    /// <summary>
    /// rel. database (patch/service release) (usare un carattere)
    /// </summary>
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string dd_pers { get; set; } = null!;

    /// <summary>
    /// Nome della tabella
    /// </summary>
    [Key]
    [StringLength(100)]
    [Unicode(false)]
    public string dd_nometab { get; set; } = null!;

    /// <summary>
    /// Aggiorna in conv. archivi (S=Si comunque,  C=Chiedi spuntato nell&apos;elenco, P=Chiedi non spuntato nell&apos;elenco)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string dd_aggiorna { get; set; } = null!;

    /// <summary>
    /// Descrizione dell&apos;archivio/tabella per l&apos;utente (da visualizzare in busconv)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? dd_descr { get; set; }
}
