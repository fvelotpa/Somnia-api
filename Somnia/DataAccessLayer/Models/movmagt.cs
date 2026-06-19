using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "mm_tipork", "mm_anno", "mm_serie", "mm_numdoc", "mm_tipospesa", "mm_codiva")]
public partial class movmagt
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Tipo Documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string mm_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short mm_anno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string mm_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    [Key]
    public int mm_numdoc { get; set; }

    /// <summary>
    /// nome file xml
    /// </summary>
    [StringLength(255)]
    public string mm_nomefile { get; set; } = null!;

    /// <summary>
    /// Data/ ora ultima creazione file
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mm_ultagg { get; set; }

    /// <summary>
    /// Nome operatore che ha creato il file
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string mm_opnome { get; set; } = null!;

    /// <summary>
    /// identificativo di spesa (nella documentazione ufficiale vedi idSpesa)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mm_idspesa { get; set; } = null!;

    /// <summary>
    /// Numero documento scontrino
    /// </summary>
    [StringLength(23)]
    [Unicode(false)]
    public string mm_numdocsc { get; set; } = null!;

    /// <summary>
    /// S/N Pagamento anticipato (non gestito)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_pagantic { get; set; } = null!;

    /// <summary>
    /// tipo operazione (I = Inserimento, V= variazione, C = canellazione, R = rimborso)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_tipoop { get; set; } = null!;

    /// <summary>
    /// codice fiscale del cliente
    /// </summary>
    [StringLength(16)]
    [Unicode(false)]
    public string mm_cfclie { get; set; } = null!;

    /// <summary>
    /// tipo spesa (Tk, FC, Fv, ...) &apos; &apos; = non impostato
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string mm_tipospesa { get; set; } = null!;

    /// <summary>
    /// 1 = pronto soccorso (solo con tipospesa = TK, 2 solo con tipospesa = SR (visita in intramoenia)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_fltipospesa { get; set; } = null!;

    /// <summary>
    /// Importo totale (comprensivo di iva e bolli = testmag.tm_totdoc)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mm_importo { get; set; }

    /// <summary>
    /// identificativo di spesa per cui viene chiesto il rimborso
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mm_idspesarimb { get; set; } = null!;

    /// <summary>
    /// Data documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mm_datdoc { get; set; }

    /// <summary>
    /// Data pagamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mm_datpag { get; set; }

    /// <summary>
    /// S/N: modulo tessera sanitaria: se S il documento non verrà trasmesso/comunicato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_tsnocomun { get; set; } = null!;

    /// <summary>
    /// Codice Iva
    /// </summary>
    [Key]
    public short mm_codiva { get; set; }

    /// <summary>
    /// Pagamento tracciabile
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mm_tracciabile { get; set; } = null!;
}
