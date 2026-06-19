using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("wfilink")]
public partial class wfilink
{
    /// <summary>
    /// Id Link
    /// </summary>
    [Key]
    public int wfl_idilink { get; set; }

    /// <summary>
    /// Tipo Oggetto Gestionale (WFTIPOGG)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string wfl_tipogg { get; set; } = null!;

    /// <summary>
    /// Nome programma che genera l&apos;oggetto gestionale
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string wfl_nomprog { get; set; } = null!;

    /// <summary>
    /// Nome Tabella Oggetto Gestionale
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string wfl_nomtab { get; set; } = null!;

    /// <summary>
    /// Codice Ditta
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string wfl_codditt { get; set; } = null!;

    /// <summary>
    /// Tipo Record
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string wfl_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    public short wfl_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string wfl_serie { get; set; } = null!;

    /// <summary>
    /// Numero Documento
    /// </summary>
    public int wfl_numdoc { get; set; }

    /// <summary>
    /// Riga
    /// </summary>
    public int wfl_riga { get; set; }

    /// <summary>
    /// N° Versione
    /// </summary>
    public int wfl_vers { get; set; }

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string wfl_codart { get; set; } = null!;

    /// <summary>
    /// Codice Conto
    /// </summary>
    public int wfl_conto { get; set; }

    /// <summary>
    /// Codice
    /// </summary>
    public int wfl_codice { get; set; }
}
