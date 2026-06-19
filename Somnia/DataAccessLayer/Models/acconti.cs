using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ac_progr")]
[Table("acconti")]
[Index("codditt", "ac_tdtipork", "ac_tdanno", "ac_tdserie", "ac_tdnumord", Name = "acconti_key1")]
[Index("codditt", "ac_tmtiporkfatt", "ac_tmannofatt", "ac_tmseriefatt", "ac_tmnumdocfatt", Name = "acconti_key2")]
public partial class acconti
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Numero progressivo (idendificativo record)
    /// </summary>
    [Key]
    public int ac_progr { get; set; }

    /// <summary>
    /// Data acconto
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ac_datacc { get; set; }

    /// <summary>
    /// Conto Cliente
    /// </summary>
    public int ac_conto { get; set; }

    /// <summary>
    /// Importo acconto 1, prima aliquota in Euro
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ac_impacc1 { get; set; }

    /// <summary>
    /// Importo acconto 2, prima aliquota in Euro
    /// </summary>
    [Column(TypeName = "money")]
    public decimal ac_impacc2 { get; set; }

    /// <summary>
    /// Tipo ordine (riferimenti a TESTORD)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_tdtipork { get; set; } = null!;

    /// <summary>
    /// Anno ordine (riferimenti a TESTORD)
    /// </summary>
    public short ac_tdanno { get; set; }

    /// <summary>
    /// Serie ordine (riferimenti a TESTORD)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ac_tdserie { get; set; } = null!;

    /// <summary>
    /// Numero ordine (riferimenti a TESTORD)
    /// </summary>
    public int ac_tdnumord { get; set; }

    /// <summary>
    /// Tipo documento (riferimenti a TESTMAG)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ac_tmtipork { get; set; } = null!;

    /// <summary>
    /// Anno documento (riferimenti a TESTMAG)
    /// </summary>
    public short ac_tmanno { get; set; }

    /// <summary>
    /// Serie documento (riferimenti a TESTMAG)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ac_tmserie { get; set; } = null!;

    /// <summary>
    /// Numero documento (riferimenti a TESTMAG)
    /// </summary>
    public int ac_tmnumdoc { get; set; }

    /// <summary>
    /// Tipo fattura (riferimenti a TESTMAG)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ac_tmtiporkfatt { get; set; } = null!;

    /// <summary>
    /// Anno fattura (riferimenti a TESTMAG)
    /// </summary>
    public short ac_tmannofatt { get; set; }

    /// <summary>
    /// Serie fattura (riferimenti a TESTMAG)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string ac_tmseriefatt { get; set; } = null!;

    /// <summary>
    /// Numero fattura (riferimenti a TESTMAG)
    /// </summary>
    public int ac_tmnumdocfatt { get; set; }

    /// <summary>
    /// Data registrazione contabilizzazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ac_datreg { get; set; }

    /// <summary>
    /// Numero registrazione contabilizzazione
    /// </summary>
    public int ac_numreg { get; set; }

    /// <summary>
    /// Codice Iva importo acconto 1
    /// </summary>
    public short ac_codciva1 { get; set; }

    /// <summary>
    /// Codice Iva importo acconto 2
    /// </summary>
    public short ac_codciva2 { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ac_descrizione { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? ac_note { get; set; }

    /// <summary>
    /// Codice valuta
    /// </summary>
    public short ac_codvalu { get; set; }

    /// <summary>
    /// Cambio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ac_cambio { get; set; }
}
