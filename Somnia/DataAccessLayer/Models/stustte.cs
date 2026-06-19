using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Studi di settore : tabella rilanci dati-struttura telematico
/// </summary>
[PrimaryKey("std_codstse", "std_anno", "std_tipork", "std_order")]
[Table("stustte")]
public partial class stustte
{
    /// <summary>
    /// Cod. studio di settore
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string std_codstse { get; set; } = null!;

    /// <summary>
    /// anno
    /// </summary>
    [Key]
    public short std_anno { get; set; }

    /// <summary>
    /// tipo di record
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string std_tipork { get; set; } = null!;

    /// <summary>
    /// ordinamento nel file telematico (byte di inizio per gli S)
    /// </summary>
    [Key]
    public short std_order { get; set; }

    /// <summary>
    /// lunghezza del campo
    /// </summary>
    public short std_lenght { get; set; }

    /// <summary>
    /// ammesso anche valore zero in estrazione telematico
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string std_zeroallow { get; set; } = null!;

    /// <summary>
    /// tipo campo (A=alfanum. N=numerico)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string std_datatype { get; set; } = null!;

    /// <summary>
    /// Tag del controllo associato
    /// </summary>
    [StringLength(32)]
    [Unicode(false)]
    public string std_ctrltag { get; set; } = null!;

    /// <summary>
    /// codice del telematico per record &lt;&gt;S
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string? std_codtele { get; set; }

    /// <summary>
    /// Formato del campo utile per la stampa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? std_formato { get; set; }

    /// <summary>
    /// Descrizione del campo
    /// </summary>
    [Unicode(false)]
    public string? std_desc { get; set; }
}
