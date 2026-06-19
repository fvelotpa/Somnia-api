using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "gi_code")]
[Table("apgirov")]
public partial class apgirov
{
    /// <summary>
    /// Ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice identificativo
    /// </summary>
    [Key]
    public int gi_code { get; set; }

    /// <summary>
    /// Codice agente
    /// </summary>
    public short gi_codcage { get; set; }

    /// <summary>
    /// Codice conto
    /// </summary>
    public int gi_conto { get; set; }

    /// <summary>
    /// Codice destinazione diversa
    /// </summary>
    public int gi_coddest { get; set; }

    /// <summary>
    /// Frequenza giro visita
    /// </summary>
    public short gi_frequenza { get; set; }

    /// <summary>
    /// Prima settimana
    /// </summary>
    public short gi_primasettimana { get; set; }

    /// <summary>
    /// Ultima settimana
    /// </summary>
    public short gi_ultimasettimana { get; set; }

    /// <summary>
    /// Giorno della settimana
    /// </summary>
    public short gi_giorno { get; set; }

    /// <summary>
    /// Sequenza ordinamento
    /// </summary>
    public short gi_sequenza { get; set; }

    /// <summary>
    /// Dalle ore
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal gi_dalleore { get; set; }

    /// <summary>
    /// Alle ore
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal gi_alleore { get; set; }

    /// <summary>
    /// Anno
    /// </summary>
    public short gi_anno { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? gi_note { get; set; }
}
